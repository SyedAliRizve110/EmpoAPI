using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Attendence.GetTodayAttendance;

public class GetTodayAttendanceQuery : IQuery<List<EmployeeAttendanceModel>>
{
    public Guid EmployeeId { get; private set; }

    public static GetTodayAttendanceQuery Create(Guid employeeId)
    {
        return new GetTodayAttendanceQuery
        {
            EmployeeId = employeeId
        };
    }
}
