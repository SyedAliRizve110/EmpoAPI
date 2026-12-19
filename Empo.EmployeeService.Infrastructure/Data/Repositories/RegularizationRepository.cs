using Empo.EmployeeService.Application.Attendence.ClockOut;
using Empo.EmployeeService.Application.Attendence.Regularization.Models;
using Empo.EmployeeService.Application.Attendence.ServiceInterface;
using Empo.EmployeeService.Application.Enums;
using Empo.EmployeeService.Infrastructure.Data.Entities.Employee;
using Empo.EmployeeService.Infrastructure.Data.Services;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Infrastructure.Data.Repositories;

public class RegularizationRepository : IRegularizationService
{
    private readonly EmployeeContext _dbContext;

    public RegularizationRepository(EmployeeContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<RegularizationValidationContext> GetRegularizationValidationContextAsync(
        Guid employeeId,
        Guid? attendanceId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var employeeInfo = await GetEmployeeStartInfoAsync(employeeId, cancellationToken);
        if (employeeInfo == null)
            return new RegularizationValidationContext { EmployeeExists = false };

        var timeZoneId = await GetTenantTimeZoneIdAsync(employeeInfo.Value.TenantId, cancellationToken);
        var employeeStartDate = employeeInfo.Value.DateOfJoining
            ?? AutoClockOutJobService.ResolveTenantLocalDate(employeeInfo.Value.DateCreated, timeZoneId);

        return new RegularizationValidationContext
        {
            EmployeeExists = true,
            TenantToday = AutoClockOutJobService.ResolveTenantLocalDate(DateTime.UtcNow, timeZoneId),
            EmployeeStartDate = employeeStartDate,
            TargetAttendance = await GetTargetAttendanceSnapshotAsync(attendanceId, cancellationToken),
            HasApprovedFullDayLeaveOnDate = await HasApprovedFullDayLeaveOnDateAsync(employeeId, date, cancellationToken),
            HasPendingRegularizationOnDate = await HasPendingRegularizationOnDateAsync(employeeId, date, cancellationToken)
        };
    }

    public async Task<AttendanceRegularizationModel> CreateRegularizationAsync(
        CreateRegularizationModel model,
        CancellationToken cancellationToken = default)
    {
        var entity = new AttendanceRegularizationEntity
        {
            EmployeeId = model.EmployeeId,
            AttendanceId = model.AttendanceId,
            Date = model.Date,
            RequestedClockInTime = model.RequestedClockInTime,
            RequestedClockOutTime = model.RequestedClockOutTime,
            Reason = model.Reason,
            Status = RegularizationRequestStatus.Pending
        };

        await _dbContext.AttendanceRegularization.AddAsync(entity, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetRegularizationModelByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<List<AttendanceRegularizationModel>> GetPendingRegularizationsAsync(
        Guid? managerEmployeeId,
        bool includeAllTeams,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.AttendanceRegularization
            .AsNoTracking()
            .Where(r => r.Status == RegularizationRequestStatus.Pending);

        if (managerEmployeeId.HasValue)
            query = query.Where(r => r.EmployeeId != managerEmployeeId.Value);

        if (!includeAllTeams)
        {
            var managerId = managerEmployeeId!.Value;
            query = query.Where(r =>
                (r.Employee.Department != null && r.Employee.Department.ManagerId == managerId)
                || (r.Employee.Branch != null && r.Employee.Branch.ManagerId == managerId));
        }

        var items = await ProjectRegularizationModels(query)
            .OrderByDescending(r => r.Date)
            .ThenByDescending(r => r.DateCreated)
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            item.CalculatedWorkedHours = ClockOutCommandHandler.CalculateWorkingHours(
                item.RequestedClockInTime,
                item.RequestedClockOutTime);
        }

        return items;
    }

    public async Task<RegularizationApprovalDetails?> GetRegularizationApprovalDetailsAsync(
        Guid requestId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.AttendanceRegularization
            .AsNoTracking()
            .Where(r => r.Id == requestId)
            .Select(r => new RegularizationApprovalDetails
            {
                RequestId = r.Id,
                EmployeeId = r.EmployeeId,
                DepartmentManagerId = r.Employee.Department != null ? r.Employee.Department.ManagerId : null,
                BranchManagerId = r.Employee.Branch != null ? r.Employee.Branch.ManagerId : null,
                Status = r.Status,
                RequestedClockInTime = r.RequestedClockInTime,
                RequestedClockOutTime = r.RequestedClockOutTime
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<AttendanceRegularizationModel> ApproveRegularizationAsync(
        Guid requestId,
        Guid reviewerUserId,
        double workedHours,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var regularization = await _dbContext.AttendanceRegularization
            .FirstAsync(r => r.Id == requestId, cancellationToken);

        if (regularization.AttendanceId.HasValue)
        {
            var attendance = await _dbContext.Attendence
                .FirstOrDefaultAsync(a => a.Id == regularization.AttendanceId.Value, cancellationToken);

            if (attendance != null)
            {
                attendance.ClockInTime = regularization.RequestedClockInTime;
                attendance.ClockOutTime = regularization.RequestedClockOutTime;
                attendance.WorkedHours = workedHours;
                attendance.Status = AttendanceSessionStatus.InActive;
                attendance.IsRegularized = true;
            }
        }
        else
        {
            var createdAttendance = new EmployeeAttendanceEntity
            {
                EmployeeId = regularization.EmployeeId,
                Date = regularization.Date,
                ClockInTime = regularization.RequestedClockInTime,
                ClockOutTime = regularization.RequestedClockOutTime,
                WorkedHours = workedHours,
                Status = AttendanceSessionStatus.InActive,
                IsAutoClockedOut = false,
                IsRegularized = true,
                ClockInDevice = "Regularized",
                ClockOutDevice = "Regularized"
            };

            await _dbContext.Attendence.AddAsync(createdAttendance, cancellationToken);
            regularization.Attendance = createdAttendance;
        }

        regularization.Status = RegularizationRequestStatus.Approved;
        regularization.ReviewedByUserId = reviewerUserId;
        regularization.ReviewedAtUtc = DateTime.UtcNow;
        regularization.RejectionReason = null;

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return await GetRegularizationModelByIdAsync(regularization.Id, cancellationToken);
    }

    public async Task<AttendanceRegularizationModel> RejectRegularizationAsync(
        Guid requestId,
        Guid reviewerUserId,
        string? rejectionReason,
        CancellationToken cancellationToken = default)
    {
        var regularization = await _dbContext.AttendanceRegularization
            .FirstAsync(r => r.Id == requestId, cancellationToken);

        regularization.Status = RegularizationRequestStatus.Rejected;
        regularization.ReviewedByUserId = reviewerUserId;
        regularization.ReviewedAtUtc = DateTime.UtcNow;
        regularization.RejectionReason = rejectionReason;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetRegularizationModelByIdAsync(regularization.Id, cancellationToken);
    }

    private async Task<AttendanceRegularizationModel> GetRegularizationModelByIdAsync(
        Guid requestId,
        CancellationToken cancellationToken)
    {
        var item = await ProjectRegularizationModels(
                _dbContext.AttendanceRegularization.AsNoTracking().Where(r => r.Id == requestId))
            .FirstAsync(cancellationToken);

        item.CalculatedWorkedHours = ClockOutCommandHandler.CalculateWorkingHours(
            item.RequestedClockInTime,
            item.RequestedClockOutTime);

        return item;
    }

    private async Task<(Guid TenantId, DateOnly? DateOfJoining, DateTime DateCreated)?> GetEmployeeStartInfoAsync(
        Guid employeeId,
        CancellationToken cancellationToken)
    {
        var info = await _dbContext.Employee
            .AsNoTracking()
            .Where(e => e.Id == employeeId)
            .Select(e => new { e.TenantId, e.DateOfJoining, e.DateCreated })
            .FirstOrDefaultAsync(cancellationToken);

        return info == null ? null : (info.TenantId, info.DateOfJoining, info.DateCreated);
    }

    private Task<string?> GetTenantTimeZoneIdAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        return _dbContext.Tenant
            .AsNoTracking()
            .Where(t => t.Id == tenantId)
            .Select(t => t.TimeZoneId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private Task<RegularizationAttendanceSnapshot?> GetTargetAttendanceSnapshotAsync(
        Guid? attendanceId,
        CancellationToken cancellationToken)
    {
        if (!attendanceId.HasValue)
            return Task.FromResult<RegularizationAttendanceSnapshot?>(null);

        return _dbContext.Attendence
            .AsNoTracking()
            .Where(a => a.Id == attendanceId.Value)
            .Select(a => new RegularizationAttendanceSnapshot
            {
                Id = a.Id,
                EmployeeId = a.EmployeeId,
                Date = a.Date,
                Status = a.Status
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    private Task<bool> HasApprovedFullDayLeaveOnDateAsync(
        Guid employeeId,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        var dateStart = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dateEnd = date.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        return _dbContext.LeaveRequest
            .AsNoTracking()
            .AnyAsync(l => l.EmployeeId == employeeId
                && l.Status == LeaveRequestStatus.Approved
                && l.NumberOfDays >= 1m
                && l.StartDate <= dateEnd
                && l.EndDate >= dateStart, cancellationToken);
    }

    private Task<bool> HasPendingRegularizationOnDateAsync(
        Guid employeeId,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        return _dbContext.AttendanceRegularization
            .AsNoTracking()
            .AnyAsync(r => r.EmployeeId == employeeId
                && r.Date == date
                && r.Status == RegularizationRequestStatus.Pending, cancellationToken);
    }

    private static IQueryable<AttendanceRegularizationModel> ProjectRegularizationModels(
        IQueryable<AttendanceRegularizationEntity> query)
    {
        return query.Select(r => new AttendanceRegularizationModel
        {
            Id = r.Id,
            EmployeeId = r.EmployeeId,
            EmployeeName = (r.Employee.FirstName + " " + r.Employee.LastName).Trim(),
            DepartmentName = r.Employee.Department != null ? r.Employee.Department.Name : null,
            BranchName = r.Employee.Branch != null ? r.Employee.Branch.Name : null,
            AttendanceId = r.AttendanceId,
            Date = r.Date,
            OriginalClockInTime = r.Attendance != null ? r.Attendance.ClockInTime : null,
            OriginalClockOutTime = r.Attendance != null ? r.Attendance.ClockOutTime : null,
            RequestedClockInTime = r.RequestedClockInTime,
            RequestedClockOutTime = r.RequestedClockOutTime,
            Reason = r.Reason,
            Status = r.Status,
            ReviewedByUserId = r.ReviewedByUserId,
            ReviewedAtUtc = r.ReviewedAtUtc,
            RejectionReason = r.RejectionReason,
            DateCreated = r.DateCreated
        });
    }
}
