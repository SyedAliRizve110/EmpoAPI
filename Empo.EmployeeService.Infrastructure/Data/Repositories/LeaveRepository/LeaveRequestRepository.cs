using Empo.BuildingBlocks.Application.SharedModels;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Enums;
using Empo.EmployeeService.Application.Leaves.LeaveRequest;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.ApplyLeaveRequest;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.ListLeaveRequests;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.OnLeaveToday;
using Empo.EmployeeService.Application.Models;
using Empo.EmployeeService.Infrastructure.Data.Entities.Leave;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Empo.EmployeeService.Infrastructure.Data.Repositories.LeaveRepository;

public class LeaveRequestRepository : ILeaveRequestService
{
    private readonly EmployeeContext _dbContext;
    private readonly IUserContextService _userContextService;

    private static readonly Expression<Func<LeaveRequestEntity, LeaveRequestModel>> ProjectToModel = lr => new LeaveRequestModel
    {
        Id = lr.Id,
        EmployeeId = lr.EmployeeId,
        EmployeeName = lr.Employee != null ? (lr.Employee.FirstName + " " + lr.Employee.LastName).Trim() : string.Empty,
        EmployeeEmail = lr.Employee != null ? lr.Employee.Email : string.Empty,
        LeaveTypeId = lr.LeaveTypeId,
        LeaveTypeName = lr.LeaveType != null ? lr.LeaveType.Name : string.Empty,
        StartDate = lr.StartDate,
        EndDate = lr.EndDate,
        NumberOfDays = lr.NumberOfDays,
        Reason = lr.Reason,
        Status = lr.Status,
        AppliedAt = lr.AppliedAt,
        ApprovedByUserId = lr.ApprovedByUserId,
        ApprovedDate = lr.ApprovedDate,
        RejectionReason = lr.RejectionReason,
        DepartmentName = lr.Employee != null && lr.Employee.Department != null ? lr.Employee.Department.Name : null,
        BranchName = lr.Employee != null && lr.Employee.Branch != null ? lr.Employee.Branch.Name : null
    };

    private static DateTime ToUtcDate(DateTime dt) => DateTime.SpecifyKind(dt.Date, DateTimeKind.Utc);

    public LeaveRequestRepository(EmployeeContext dbContext, IUserContextService userContextService)
    {
        _dbContext = dbContext;
        _userContextService = userContextService;
    }

    public async Task<LeaveRequestDto> ApplyAsync(ApplyLeaveRequestRequest request, Guid employeeId, decimal numberOfDays)
    {
        var entity = new LeaveRequestEntity
        {
            EmployeeId = employeeId,
            LeaveTypeId = request.LeaveTypeId,
            StartDate = ToUtcDate(request.StartDate),
            EndDate = ToUtcDate(request.EndDate),
            NumberOfDays = numberOfDays,
            Reason = request.Reason,
            Status = LeaveRequestStatus.Pending,
            AppliedAt = DateTime.UtcNow
        };

        await _dbContext.LeaveRequest.AddAsync(entity);
        await _dbContext.SaveChangesAsync();

        return new LeaveRequestDto { Id = entity.Id };
    }

    public async Task<LeaveDaysCalculationModel> CalculateWorkingDaysAsync(Guid employeeId, DateTime startDate, DateTime endDate, bool isHalfDay = false)
    {
        var start = startDate.Date;
        var end = endDate.Date;

        var startDateOnly = DateOnly.FromDateTime(start);
        var endDateOnly = DateOnly.FromDateTime(end);

        var holidayDates = await _dbContext.Holiday
            .Where(h => h.Date >= startDateOnly &&
                        h.Date <= endDateOnly)
            .Select(h => h.Date)
            .Distinct()
            .ToListAsync();

        var holidaySet = holidayDates.ToHashSet();

        int calendarDays = 0;
        int weekendDays = 0;
        int holidayDays = 0;
        decimal workingDays = 0;

        for (var date = start; date <= end; date = date.AddDays(1))
        {
            calendarDays++;

            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
            {
                weekendDays++;
            }
            else if (holidaySet.Contains(DateOnly.FromDateTime(date)))
            {
                holidayDays++;
            }
            else
            {
                workingDays++;
            }
        }

        if (isHalfDay && start == end && workingDays == 1)
        {
            workingDays = 0.5m;
        }

        return new LeaveDaysCalculationModel
        {
            CalendarDays = calendarDays,
            WeekendDays = weekendDays,
            HolidayDays = holidayDays,
            WorkingDays = workingDays
        };
    }

    public async Task<List<LeaveRequestModel>> GetUpcomingByEmployeeIdAsync(Guid employeeId)
    {
        var today = ToUtcDate(DateTime.UtcNow);

        var requests = await _dbContext.LeaveRequest
            .Include(lr => lr.LeaveType)
            .Include(lr => lr.Employee)
                .ThenInclude(e => e.Department)
            .Include(lr => lr.Employee)
                .ThenInclude(e => e.Branch)
            .Where(lr => lr.EmployeeId == employeeId && lr.StartDate.Date >= today)
            .OrderBy(lr => lr.StartDate)
            .Select(ProjectToModel)
            .AsNoTracking()
            .ToListAsync();

        return requests;
    }

    public async Task<List<LeaveRequestModel>> GetHistoryByEmployeeIdAsync(Guid employeeId, int? year = null)
    {

        int targetYear = year ?? DateTime.UtcNow.Year;

        var requests = await _dbContext.LeaveRequest
            .Include(lr => lr.LeaveType)
            .Include(lr => lr.Employee)
                .ThenInclude(e => e.Department)
            .Include(lr => lr.Employee)
                .ThenInclude(e => e.Branch)
            .Where(lr => lr.EmployeeId == employeeId && (lr.StartDate.Year == targetYear || lr.AppliedAt.Year == targetYear))
            .OrderByDescending(lr => lr.AppliedAt)
            .Select(ProjectToModel)
            .AsNoTracking()
            .ToListAsync();

        return requests;
    }

    public async Task<List<LeaveRequestModel>> GetByManagerIdAsync(Guid managerId)
    {
        var requests = await _dbContext.LeaveRequest
            .Include(lr => lr.LeaveType)
            .Include(lr => lr.Employee)
                .ThenInclude(e => e.Department)
            .Include(lr => lr.Employee)
                .ThenInclude(e => e.Branch)
            .Where(lr => (lr.Employee.Department != null && lr.Employee.Department.ManagerId == managerId) ||
                         (lr.Employee.Branch != null && lr.Employee.Branch.ManagerId == managerId))
            .OrderByDescending(lr => lr.AppliedAt)
            .Select(ProjectToModel)
            .AsNoTracking()
            .ToListAsync();

        return requests;
    }

    public async Task<LeaveRequestListResponse> ListAsync(LeaveRequestListRequest request)
    {
        var query = _dbContext.LeaveRequest
            .Include(lr => lr.LeaveType)
            .Include(lr => lr.Employee)
                .ThenInclude(e => e.Department)
            .Include(lr => lr.Employee)
                .ThenInclude(e => e.Branch)
            .AsNoTracking()
            .AsQueryable();

        if (request.Status.HasValue)
        {
            query = query.Where(lr => lr.Status == request.Status.Value);
        }

        if (request.EmployeeId.HasValue && request.EmployeeId.Value != Guid.Empty)
        {
            query = query.Where(lr => lr.EmployeeId == request.EmployeeId.Value);
        }

        if (request.DepartmentId.HasValue && request.DepartmentId.Value != Guid.Empty)
        {
            query = query.Where(lr => lr.Employee.DepartmentId == request.DepartmentId.Value);
        }

        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
        {
            query = query.Where(lr => lr.Employee.BranchId == request.BranchId.Value);
        }

        if (request.LeaveTypeId.HasValue && request.LeaveTypeId.Value != Guid.Empty)
        {
            query = query.Where(lr => lr.LeaveTypeId == request.LeaveTypeId.Value);
        }

        if (request.Year.HasValue)
        {
            query = query.Where(lr => lr.StartDate.Year == request.Year.Value || lr.AppliedAt.Year == request.Year.Value);
        }

        if (request.FromDate.HasValue)
        {
            var from = ToUtcDate(request.FromDate.Value);
            query = query.Where(lr => lr.EndDate.Date >= from);
        }

        if (request.ToDate.HasValue)
        {
            var to = ToUtcDate(request.ToDate.Value);
            query = query.Where(lr => lr.StartDate.Date <= to);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var likeSearch = $"%{request.Search.Trim()}%";
            query = query.Where(lr =>
                EF.Functions.Like(lr.Employee.FirstName, likeSearch) ||
                EF.Functions.Like(lr.Employee.LastName, likeSearch) ||
                EF.Functions.Like(lr.Employee.Email, likeSearch) ||
                EF.Functions.Like(lr.LeaveType.Name, likeSearch) ||
                (lr.Reason != null && EF.Functions.Like(lr.Reason, likeSearch)));
        }

        var totalRecords = await query.CountAsync();

        bool isAsc = request.SortDirection == SortDirection.Asc;
        var orderedQuery = (request.SortBy?.Trim().ToLowerInvariant()) switch
        {
            "startdate" => isAsc ? query.OrderBy(lr => lr.StartDate) : query.OrderByDescending(lr => lr.StartDate),
            "status" => isAsc ? query.OrderBy(lr => lr.Status) : query.OrderByDescending(lr => lr.Status),
            "numberofdays" => isAsc ? query.OrderBy(lr => lr.NumberOfDays) : query.OrderByDescending(lr => lr.NumberOfDays),
            _ => isAsc ? query.OrderBy(lr => lr.AppliedAt) : query.OrderByDescending(lr => lr.AppliedAt)
        };

        var collection = await orderedQuery
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(ProjectToModel)
            .ToListAsync();

        return new LeaveRequestListResponse
        {
            Collection = collection,
            TotalRecords = totalRecords
        };
    }

    public async Task<bool> IsLeaveRequestExistAsync(Guid leaveId)
    {
        return await _dbContext.LeaveRequest.AnyAsync(lr => lr.Id == leaveId && lr.Status == LeaveRequestStatus.Pending);
    }

    public async Task<bool> HasOverlappingLeaveRequestAsync(Guid employeeId, DateTime startDate, DateTime endDate)
    {
        var start = ToUtcDate(startDate);
        var end = ToUtcDate(endDate);

        return await _dbContext.LeaveRequest.AnyAsync(lr =>
            lr.EmployeeId == employeeId &&
            (lr.Status == LeaveRequestStatus.Pending || lr.Status == LeaveRequestStatus.Approved) &&
            lr.StartDate.Date <= end &&
            lr.EndDate.Date >= start);
    }

    public async Task<LeaveRequestDto> ApproveAsync(Guid leaveId)
    {
        var leaveRequest = await _dbContext.LeaveRequest
            .Include(lr => lr.LeaveType)
            .FirstOrDefaultAsync(lr => lr.Id == leaveId);

        leaveRequest.Status = LeaveRequestStatus.Approved;
        leaveRequest.ApprovedByUserId = _userContextService.GetUserId();
        leaveRequest.ApprovedDate = DateTime.UtcNow;

        // Update leave balance Used days for this employee, leave type, and year
        int leaveYear = leaveRequest.StartDate.Year;
        var balance = await _dbContext.EmployeeLeaveBalance
            .FirstOrDefaultAsync(b => b.EmployeeId == leaveRequest.EmployeeId &&
                                      b.LeaveTypeId == leaveRequest.LeaveTypeId &&
                                      b.Year == leaveYear);

        if (balance != null)
        {
            balance.Used += leaveRequest.NumberOfDays;
        }

        await _dbContext.SaveChangesAsync();
        return new LeaveRequestDto { Id = leaveRequest.Id };
    }

    public async Task<LeaveRequestDto> RejectAsync(Guid leaveId, string? rejectionReason)
    {
        var leaveRequest = await _dbContext.LeaveRequest.FirstOrDefaultAsync(lr => lr.Id == leaveId);

        leaveRequest.Status = LeaveRequestStatus.Rejected;
        leaveRequest.RejectionReason = rejectionReason;
        leaveRequest.ApprovedByUserId = _userContextService.GetUserId();
        leaveRequest.ApprovedDate = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
        return new LeaveRequestDto { Id = leaveRequest.Id };
    }

    public async Task<LeaveApprovalDetails?> GetApprovalDetailsAsync(Guid leaveId)
    {
        return await _dbContext.LeaveRequest
            .Where(lr => lr.Id == leaveId)
            .Select(lr => new LeaveApprovalDetails(
                lr.EmployeeId,
                lr.Employee.Department != null ? lr.Employee.Department.ManagerId : null,
                lr.Employee.Branch != null ? lr.Employee.Branch.ManagerId : null,
                lr.Status == LeaveRequestStatus.Pending,
                lr.LeaveTypeId,
                lr.LeaveType != null ? lr.LeaveType.Name : string.Empty,
                lr.LeaveType != null && lr.LeaveType.IsPaid,
                lr.StartDate.Year,
                lr.NumberOfDays))
            .FirstOrDefaultAsync();
    }

    public async Task<LeaveCancelDetails?> GetCancelDetailsAsync(Guid leaveId)
    {
        return await _dbContext.LeaveRequest
            .Where(lr => lr.Id == leaveId)
            .Select(lr => new LeaveCancelDetails(lr.EmployeeId, lr.Status, lr.StartDate))
            .FirstOrDefaultAsync();
    }

    public async Task<Guid?> GetEmployeeIdByLeaveIdAsync(Guid leaveId)
    {
        return await _dbContext.LeaveRequest
            .Where(lr => lr.Id == leaveId)
            .Select(lr => (Guid?)lr.EmployeeId)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> IsLeaveRequesCancelable(Guid leaveId)
    {
        var leaveReq = await _dbContext.LeaveRequest.FirstOrDefaultAsync(lr => lr.Id == leaveId);
        if (leaveReq == null)
        {
            return false;
        }
        if (leaveReq.Status == LeaveRequestStatus.Cancelled || leaveReq.Status == LeaveRequestStatus.Rejected)
        {
            return false;
        }
        return true;
    }
    public async Task<LeaveRequestDto> CancelAsync(Guid leaveId)
    {
        var leaveRequest = await _dbContext.LeaveRequest.FirstOrDefaultAsync(lr => lr.Id == leaveId);

        // If previously approved, revert the used leave balance
        if (leaveRequest.Status == LeaveRequestStatus.Approved)
        {
            int leaveYear = leaveRequest.StartDate.Year;
            var balance = await _dbContext.EmployeeLeaveBalance
                .FirstOrDefaultAsync(b => b.EmployeeId == leaveRequest.EmployeeId &&
                                          b.LeaveTypeId == leaveRequest.LeaveTypeId &&
                                          b.Year == leaveYear);

            if (balance != null)
            {
                balance.Used = Math.Max(0, balance.Used - leaveRequest.NumberOfDays);
            }
        }

        leaveRequest.Status = LeaveRequestStatus.Cancelled;

        await _dbContext.SaveChangesAsync();
        return new LeaveRequestDto { Id = leaveRequest.Id };
    }

    public async Task<List<OnLeaveTodayModel>> GetOnLeaveTodayAsync()
    {
        var todayStart = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);
        var todayEnd = todayStart.AddDays(1).AddTicks(-1);

        return await _dbContext.LeaveRequest
            .AsNoTracking()
            .Where(l => l.Status == LeaveRequestStatus.Approved
                && l.Employee.IsActive
                && l.StartDate <= todayEnd
                && l.EndDate >= todayStart)
            .OrderBy(l => l.Employee.FirstName)
            .ThenBy(l => l.Employee.LastName)
            .Select(l => new OnLeaveTodayModel
            {
                EmployeeId = l.EmployeeId,
                EmployeeName = (l.Employee.FirstName + " " + l.Employee.LastName).Trim(),
                DepartmentName = l.Employee.Department != null ? l.Employee.Department.Name : null,
                BranchName = l.Employee.Branch != null ? l.Employee.Branch.Name : null,
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                IsHalfDay = l.NumberOfDays > 0 && l.NumberOfDays < 1m
            })
            .ToListAsync();
    }
}
