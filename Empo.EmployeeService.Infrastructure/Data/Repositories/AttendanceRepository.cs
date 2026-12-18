using AutoMapper;
using Empo.BuildingBlocks.Application.SharedModels;
using Empo.EmployeeService.Application.Attendence;
using Empo.EmployeeService.Application.Attendence.ActiveEmployeesList;
using Empo.EmployeeService.Application.Attendence.AttendenceList;
using Empo.EmployeeService.Application.Attendence.GetAttendanceSummary;
using Empo.EmployeeService.Application.Attendence.GetTeamAttendance;
using Empo.EmployeeService.Application.Attendence.ServiceInterface;
using Empo.EmployeeService.Application.Enums;
using Empo.EmployeeService.Infrastructure.Data.Entities.Employee;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Infrastructure.Data.Repositories;

public class AttendanceRepository : IAttendanceService
{
    private DbSet<EmployeeAttendanceEntity> _dbSet;
    protected EmployeeContext _dbContext { get; set; }

    private IMapper _mapper { get; }

    public AttendanceRepository(EmployeeContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _dbSet = _dbContext.Set<EmployeeAttendanceEntity>();
        _mapper = mapper;
    }

    public async Task<bool> CheckAnyOpenSession(Guid employeeId)
    {
        var IfSession = _dbContext.Attendence.Where(x => x.EmployeeId == employeeId && x.Status == AttendanceSessionStatus.Active && x.Date == DateOnly.FromDateTime(DateTime.Today));
        if (IfSession.Any()) return true;
        else return false;
    }

    public async Task<Guid> ClockIn(EmployeeAttendanceModel model)
    {
        var attendanceEntity = _mapper.Map<EmployeeAttendanceEntity>(model);
        var attencence = await _dbContext.Attendence.AddAsync(attendanceEntity);
        await _dbContext.SaveChangesAsync();

        return attendanceEntity.Id;
    }

    public async Task<EmployeeAttendanceModel> GetOpenSession(Guid employeeId)
    {
        var sessionEntity = await _dbContext.Attendence.Where(
            x => x.EmployeeId == employeeId &&
        x.Status == AttendanceSessionStatus.Active &&
        x.Date == DateOnly.FromDateTime(DateTime.Today)
        ).AsNoTracking().FirstOrDefaultAsync();
        var session = _mapper.Map<EmployeeAttendanceModel>(sessionEntity);
        return session;
    }

    public async Task<List<EmployeeAttendanceModel>> GetTodaySessionAsync(Guid employeeId)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var sessions = await _dbContext.Attendence
            .AsNoTracking()
            .Where(x => x.EmployeeId == employeeId && x.Date == today)
            .OrderBy(x => x.ClockInTime)
            .ToListAsync();

        return _mapper.Map<List<EmployeeAttendanceModel>>(sessions);
    }

    public async Task<Guid> ClockOut(EmployeeAttendanceModel model)
    {
        var attendanceEntity = _mapper.Map<EmployeeAttendanceEntity>(model);
        _dbSet.Update(attendanceEntity);
        await _dbContext.SaveChangesAsync();
        return attendanceEntity.Id;
    }

    public async Task<AttendanceListResponse> ListAsync(AttendanceListRequest request)
    {
        var query = _dbContext.Attendence
            .AsNoTracking()
            .Include(x => x.Employee)
            .AsQueryable();

        if (GuidExtensions.IsNullOrEmptyGuid(request.employeeId) != true)
        {
            query = query.Where(x => x.EmployeeId == request.employeeId);
        }

        if (request.Date.HasValue)
        {
            query = query.Where(x => x.Date == request.Date.Value);
        }

        if (request.FromDate.HasValue)
        {
            query = query.Where(x => x.Date >= request.FromDate.Value);
        }

        if (request.ToDate.HasValue)
        {
            query = query.Where(x => x.Date <= request.ToDate.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(x => x.Status == request.Status.Value);
        }

        if (request.DepartmentId.HasValue && request.DepartmentId.Value != Guid.Empty)
        {
            query = query.Where(x => x.Employee.DepartmentId == request.DepartmentId.Value);
        }

        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
        {
            query = query.Where(x => x.Employee.BranchId == request.BranchId.Value);
        }

        var totalRecords = await query.CountAsync();
        var items = await query
            .OrderByDescending(s => s.Date)
            .ThenByDescending(s => s.ClockInTime)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return new AttendanceListResponse
        {
            Collection = _mapper.Map<IEnumerable<EmployeeAttendanceModel>>(items),
            TotalRecords = totalRecords
        };
    }

    public async Task<ActiveEmployeeListResponse> ActiveEmployeeListAsync(ActiveEmployeeListRequest request)
    {
        var query = _dbContext.Attendence
            .AsNoTracking()
            .Where(e => e.Status == AttendanceSessionStatus.Active && e.Employee.IsActive);

        if (!request.IncludeUnclosedPriorDays)
        {
            var targetDate = request.Date ?? DateOnly.FromDateTime(DateTime.Today);
            query = query.Where(e => e.Date == targetDate);
        }
        else if (request.Date.HasValue)
        {
            query = query.Where(e => e.Date <= request.Date.Value);
        }

        if (request.DepartmentId.HasValue && request.DepartmentId.Value != Guid.Empty)
        {
            query = query.Where(e => e.Employee.DepartmentId == request.DepartmentId.Value);
        }

        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
        {
            query = query.Where(e => e.Employee.BranchId == request.BranchId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.search))
        {
            string likeSearch = $"%{request.search.Trim()}%";
            query = query.Where(e =>
                EF.Functions.Like(e.Employee.LastName, likeSearch) ||
              EF.Functions.Like(e.Employee.FirstName, likeSearch) ||
                  EF.Functions.Like(e.Employee.Email, likeSearch) ||
                (e.Employee.Phone != null && EF.Functions.Like(e.Employee.Phone.Number, likeSearch)));
        }

        var totalRecords = await query.CountAsync();
        var items = await query
            .OrderBy(e => e.Employee.FirstName)
            .ThenBy(e => e.ClockInTime)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(e => new ActiveListUserModel
            {
                EmployeeId = e.EmployeeId,
                Name = (e.Employee.FirstName + " " + e.Employee.LastName).Trim(),
                DepartmentName = e.Employee.Department != null ? e.Employee.Department.Name : null,
                BranchName = e.Employee.Branch != null ? e.Employee.Branch.Name : null,
                Date = e.Date,
                ClockInTime = e.ClockInTime,
                Status = e.Status
            })
            .ToListAsync();

        return new ActiveEmployeeListResponse
        {
            Collection = items,
            TotalRecords = totalRecords
        };
    }

    public async Task<AttendanceSummaryModel> GetSummaryAsync(Guid employeeId, int year, int month)
    {
        var monthStart = new DateOnly(year, month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);
        var today = DateOnly.FromDateTime(DateTime.Today);

        var holidayDates = await _dbContext.Holiday
            .AsNoTracking()
            .Where(h => h.Date >= monthStart && h.Date <= monthEnd)
            .Select(h => h.Date)
            .ToListAsync();

        var holidaySet = holidayDates.ToHashSet();
        int workingDays = 0;
        for (var d = monthStart; d <= monthEnd; d = d.AddDays(1))
        {
            if (d.DayOfWeek != DayOfWeek.Saturday &&
                d.DayOfWeek != DayOfWeek.Sunday &&
                !holidaySet.Contains(d))
            {
                workingDays++;
            }
        }

        var sessions = await _dbContext.Attendence
            .AsNoTracking()
            .Where(a => a.EmployeeId == employeeId && a.Date >= monthStart && a.Date <= monthEnd)
            .ToListAsync();

        var presentDays = sessions.Select(s => s.Date).Distinct().Count();
        var totalHours = Math.Round(sessions.Sum(s =>
        {
            if (s.WorkedHours > 0)
                return s.WorkedHours;
            if (s.Status != AttendanceSessionStatus.Active && s.ClockOutTime != default)
                return (s.ClockOutTime - s.ClockInTime).TotalHours;
            return 0d;
        }), 2);

        var missedClockOuts = sessions.Count(s =>
            s.IsAutoClockedOut || (s.Date < today && s.Status == AttendanceSessionStatus.Active));

        var monthStartDt = monthStart.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var monthEndDt = monthEnd.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
        var approvedLeaves = await _dbContext.LeaveRequest
            .AsNoTracking()
            .Where(l => l.EmployeeId == employeeId
                && l.Status == LeaveRequestStatus.Approved
                && l.StartDate <= monthEndDt
                && l.EndDate >= monthStartDt)
            .ToListAsync();

        decimal approvedLeaveDays = 0m;
        foreach (var leave in approvedLeaves)
        {
            var start = DateOnly.FromDateTime(leave.StartDate);
            var end = DateOnly.FromDateTime(leave.EndDate);
            if (start == end && leave.NumberOfDays > 0 && leave.NumberOfDays < 1m)
            {
                if (start >= monthStart && start <= monthEnd)
                    approvedLeaveDays += leave.NumberOfDays;
                continue;
            }

            var overlapStart = start < monthStart ? monthStart : start;
            var overlapEnd = end > monthEnd ? monthEnd : end;
            for (var d = overlapStart; d <= overlapEnd; d = d.AddDays(1))
            {
                if (d.DayOfWeek != DayOfWeek.Saturday &&
                    d.DayOfWeek != DayOfWeek.Sunday &&
                    !holidaySet.Contains(d))
                {
                    approvedLeaveDays += 1m;
                }
            }
        }

        return new AttendanceSummaryModel
        {
            Year = year,
            Month = month,
            WorkingDaysInMonth = workingDays,
            PresentDays = presentDays,
            TotalWorkedHours = totalHours,
            AvgHoursPerDay = presentDays > 0 ? Math.Round(totalHours / presentDays, 2) : 0d,
            MissedClockOuts = missedClockOuts,
            ApprovedLeaveDays = approvedLeaveDays,
            HolidayCount = holidayDates.Count
        };
    }

    public async Task<List<TeamAttendanceMemberModel>> GetTeamAttendanceAsync(Guid managerId, DateOnly date)
    {
        var reportees = await _dbContext.Employee
            .AsNoTracking()
            .Where(e => e.IsActive
                && e.Id != managerId
                && ((e.Department != null && e.Department.ManagerId == managerId)
                    || (e.Branch != null && e.Branch.ManagerId == managerId)))
            .OrderBy(e => e.FirstName)
            .ThenBy(e => e.LastName)
            .Select(e => new
            {
                e.Id,
                FullName = (e.FirstName + " " + e.LastName).Trim(),
                DesignationName = e.Designation != null ? e.Designation.Name : null,
                DepartmentName = e.Department != null ? e.Department.Name : null
            })
            .ToListAsync();

        if (reportees.Count == 0)
            return new List<TeamAttendanceMemberModel>();

        var reporteeIds = reportees.Select(r => r.Id).ToList();

        var sessions = await _dbContext.Attendence
            .AsNoTracking()
            .Where(a => reporteeIds.Contains(a.EmployeeId) && a.Date == date)
            .OrderBy(a => a.ClockInTime)
            .ToListAsync();

        var sessionsByEmployee = sessions
            .GroupBy(a => a.EmployeeId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var dateStart = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dateEnd = date.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
        var onLeaveIds = (await _dbContext.LeaveRequest
            .AsNoTracking()
            .Where(l => reporteeIds.Contains(l.EmployeeId)
                && l.Status == LeaveRequestStatus.Approved
                && l.StartDate <= dateEnd
                && l.EndDate >= dateStart)
            .Select(l => l.EmployeeId)
            .Distinct()
            .ToListAsync())
            .ToHashSet();

        var isHoliday = await _dbContext.Holiday.AsNoTracking().AnyAsync(h => h.Date == date);
        var isWeekend = date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;

        var result = new List<TeamAttendanceMemberModel>(reportees.Count);
        foreach (var member in reportees)
        {
            if (sessionsByEmployee.TryGetValue(member.Id, out var empSessions) && empSessions.Count > 0)
            {
                var hasActive = empSessions.Any(s => s.Status == AttendanceSessionStatus.Active);
                double totalHours = 0d;
                foreach (var s in empSessions)
                {
                    if (s.WorkedHours > 0)
                        totalHours += s.WorkedHours;
                    else if (s.Status != AttendanceSessionStatus.Active && s.ClockOutTime != default)
                        totalHours += (s.ClockOutTime - s.ClockInTime).TotalHours;
                }

                result.Add(new TeamAttendanceMemberModel
                {
                    EmployeeId = member.Id,
                    FullName = member.FullName,
                    DesignationName = member.DesignationName,
                    DepartmentName = member.DepartmentName,
                    Status = hasActive ? "ClockedIn" : "Completed",
                    ClockInTime = empSessions.Min(s => s.ClockInTime),
                    ClockOutTime = hasActive ? null : empSessions.Max(s => s.ClockOutTime),
                    WorkedHours = totalHours > 0 ? Math.Round(totalHours, 2) : null
                });
                continue;
            }

            var status = onLeaveIds.Contains(member.Id) ? "OnLeave"
                : isHoliday ? "Holiday"
                : isWeekend ? "Weekend"
                : "NotClockedIn";

            result.Add(new TeamAttendanceMemberModel
            {
                EmployeeId = member.Id,
                FullName = member.FullName,
                DesignationName = member.DesignationName,
                DepartmentName = member.DepartmentName,
                Status = status
            });
        }

        return result;
    }
}
