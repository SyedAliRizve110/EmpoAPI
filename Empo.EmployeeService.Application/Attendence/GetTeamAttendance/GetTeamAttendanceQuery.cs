using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Attendence.GetTeamAttendance;

public class GetTeamAttendanceQuery : IQuery<List<TeamAttendanceMemberModel>>
{
    public Guid ManagerId { get; }
    public DateOnly Date { get; }

    private GetTeamAttendanceQuery(Guid managerId, DateOnly date)
    {
        ManagerId = managerId;
        Date = date;
    }

    public static GetTeamAttendanceQuery Create(Guid managerId, DateOnly? date) =>
        new(managerId, date ?? DateOnly.FromDateTime(DateTime.Today));
}
