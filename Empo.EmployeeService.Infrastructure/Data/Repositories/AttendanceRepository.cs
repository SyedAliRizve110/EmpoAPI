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
        var query = BuildAttendanceListQuery(request);
        var hasEmployeeFilter = GuidExtensions.IsNullOrEmptyGuid(request.employeeId) != true;
        var includeMissedDayRegularizations = hasEmployeeFilter
            && (!request.Status.HasValue || request.Status.Value == AttendanceSessionStatus.InActive);

        if (!includeMissedDayRegularizations)
        {
            var totalRecords = await query.CountAsync();
            var items = await query
                .OrderByDescending(s => s.Date)
                .ThenByDescending(s => s.ClockInTime)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            var models = _mapper.Map<List<EmployeeAttendanceModel>>(items);
            await EnrichWithLatestRegularizationsAsync(models);

            return new AttendanceListResponse
            {
                Collection = models,
                TotalRecords = totalRecords
            };
        }

        return await ListWithMissedDayRegularizationsAsync(request, query);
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
            !s.IsRegularized
            && (s.IsAutoClockedOut || (s.Date < today && s.Status == AttendanceSessionStatus.Active)));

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

    private IQueryable<EmployeeAttendanceEntity> BuildAttendanceListQuery(AttendanceListRequest request)
    {
        var query = _dbContext.Attendence
            .AsNoTracking()
            .Include(x => x.Employee)
            .AsQueryable();

        if (GuidExtensions.IsNullOrEmptyGuid(request.employeeId) != true)
            query = query.Where(x => x.EmployeeId == request.employeeId);

        if (request.Date.HasValue)
            query = query.Where(x => x.Date == request.Date.Value);

        if (request.FromDate.HasValue)
            query = query.Where(x => x.Date >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(x => x.Date <= request.ToDate.Value);

        if (request.Status.HasValue)
            query = query.Where(x => x.Status == request.Status.Value);

        if (request.DepartmentId.HasValue && request.DepartmentId.Value != Guid.Empty)
            query = query.Where(x => x.Employee.DepartmentId == request.DepartmentId.Value);

        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
            query = query.Where(x => x.Employee.BranchId == request.BranchId.Value);

        return query;
    }

    private async Task<AttendanceListResponse> ListWithMissedDayRegularizationsAsync(
        AttendanceListRequest request,
        IQueryable<EmployeeAttendanceEntity> sessionQuery)
    {
        var missedRegQuery = _dbContext.AttendanceRegularization
            .AsNoTracking()
            .Where(r => r.EmployeeId == request.employeeId!.Value
                && r.AttendanceId == null
                && (r.Status == RegularizationRequestStatus.Pending || r.Status == RegularizationRequestStatus.Rejected));

        if (request.Date.HasValue)
            missedRegQuery = missedRegQuery.Where(r => r.Date == request.Date.Value);

        if (request.FromDate.HasValue)
            missedRegQuery = missedRegQuery.Where(r => r.Date >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            missedRegQuery = missedRegQuery.Where(r => r.Date <= request.ToDate.Value);

        if (request.DepartmentId.HasValue && request.DepartmentId.Value != Guid.Empty)
            missedRegQuery = missedRegQuery.Where(r => r.Employee.DepartmentId == request.DepartmentId.Value);

        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
            missedRegQuery = missedRegQuery.Where(r => r.Employee.BranchId == request.BranchId.Value);

        var sessionKeys = await sessionQuery
            .Select(s => new { s.Id, s.Date, SortTime = s.ClockInTime, IsMissedReg = false })
            .ToListAsync();

        var missedKeys = await missedRegQuery
            .Select(r => new { r.Id, r.Date, SortTime = r.RequestedClockInTime, IsMissedReg = true })
            .ToListAsync();

        var orderedKeys = sessionKeys
            .Concat(missedKeys)
            .OrderByDescending(k => k.Date)
            .ThenByDescending(k => k.SortTime)
            .ToList();

        var totalRecords = orderedKeys.Count;
        var pageKeys = orderedKeys
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var sessionPageIds = pageKeys.Where(k => !k.IsMissedReg).Select(k => k.Id).ToList();
        var missedPageIds = pageKeys.Where(k => k.IsMissedReg).Select(k => k.Id).ToList();

        var sessionModelsById = new Dictionary<Guid, EmployeeAttendanceModel>();
        if (sessionPageIds.Count > 0)
        {
            var sessionEntities = await _dbContext.Attendence
                .AsNoTracking()
                .Where(s => sessionPageIds.Contains(s.Id))
                .ToListAsync();

            var sessionModels = _mapper.Map<List<EmployeeAttendanceModel>>(sessionEntities);
            await EnrichWithLatestRegularizationsAsync(sessionModels);
            sessionModelsById = sessionModels.ToDictionary(m => m.Id);
        }

        var missedModelsById = new Dictionary<Guid, EmployeeAttendanceModel>();
        if (missedPageIds.Count > 0)
        {
            var missedEntities = await _dbContext.AttendanceRegularization
                .AsNoTracking()
                .Where(r => missedPageIds.Contains(r.Id))
                .ToListAsync();

            foreach (var r in missedEntities)
            {
                missedModelsById[r.Id] = new EmployeeAttendanceModel
                {
                    Id = Guid.Empty,
                    EmployeeId = r.EmployeeId,
                    Date = r.Date,
                    ClockInTime = r.RequestedClockInTime,
                    ClockOutTime = r.RequestedClockOutTime,
                    WorkedHours = 0,
                    Status = AttendanceSessionStatus.InActive,
                    IsRegularized = false,
                    RegularizationRequestId = r.Id,
                    RegularizationStatus = r.Status,
                    RegularizationRejectionReason = r.RejectionReason,
                    RequestedClockInTime = r.RequestedClockInTime,
                    RequestedClockOutTime = r.RequestedClockOutTime
                };
            }
        }

        var collection = new List<EmployeeAttendanceModel>(pageKeys.Count);
        foreach (var key in pageKeys)
        {
            if (!key.IsMissedReg && sessionModelsById.TryGetValue(key.Id, out var sessionModel))
                collection.Add(sessionModel);
            else if (key.IsMissedReg && missedModelsById.TryGetValue(key.Id, out var missedModel))
                collection.Add(missedModel);
        }

        return new AttendanceListResponse
        {
            Collection = collection,
            TotalRecords = totalRecords
        };
    }

    private async Task EnrichWithLatestRegularizationsAsync(List<EmployeeAttendanceModel> models)
    {
        if (models.Count == 0)
            return;

        var attendanceIds = models.Select(m => m.Id).Distinct().ToList();
        var regularizations = await _dbContext.AttendanceRegularization
            .AsNoTracking()
            .Where(r => r.AttendanceId.HasValue && attendanceIds.Contains(r.AttendanceId.Value))
            .OrderByDescending(r => r.DateCreated)
            .Select(r => new
            {
                AttendanceId = r.AttendanceId!.Value,
                r.Id,
                r.Status,
                r.RejectionReason,
                r.RequestedClockInTime,
                r.RequestedClockOutTime
            })
            .ToListAsync();

        var latestByAttendanceId = regularizations
            .GroupBy(r => r.AttendanceId)
            .ToDictionary(g => g.Key, g => g.First());

        foreach (var model in models)
        {
            if (!latestByAttendanceId.TryGetValue(model.Id, out var reg))
                continue;

            model.RegularizationRequestId = reg.Id;
            model.RegularizationStatus = reg.Status;
            model.RegularizationRejectionReason = reg.RejectionReason;
            model.RequestedClockInTime = reg.RequestedClockInTime;
            model.RequestedClockOutTime = reg.RequestedClockOutTime;
        }
    }
}
