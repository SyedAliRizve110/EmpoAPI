using Empo.EmployeeService.Application.Attendence.ActiveEmployeesList;
using Empo.EmployeeService.Application.Attendence.AttendenceList;
using Empo.EmployeeService.Application.Attendence.GetAttendanceSummary;
using Empo.EmployeeService.Application.Attendence.GetTeamAttendance;

namespace Empo.EmployeeService.Application.Attendence.ServiceInterface;

public interface IAttendanceService
{
    Task<bool> CheckAnyOpenSession(Guid employeeId);
    Task<EmployeeAttendanceModel> GetOpenSession(Guid employeeId);
    Task<List<EmployeeAttendanceModel>> GetTodaySessionAsync(Guid employeeId);
    Task<Guid> ClockIn(EmployeeAttendanceModel model);
    Task<Guid> ClockOut(EmployeeAttendanceModel model);
    Task<AttendanceListResponse> ListAsync(AttendanceListRequest request);
    Task<ActiveEmployeeListResponse> ActiveEmployeeListAsync(ActiveEmployeeListRequest request);
    Task<AttendanceSummaryModel> GetSummaryAsync(Guid employeeId, int year, int month);
    Task<List<TeamAttendanceMemberModel>> GetTeamAttendanceAsync(Guid managerId, DateOnly date);
}
