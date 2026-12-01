using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.GetLeaveRequestHistory;

public class GetLeaveRequestHistoryQuery : IQuery<List<LeaveRequestModel>>
{
    public Guid EmployeeId { get; private set; }
    public int? Year { get; private set; }

    public static GetLeaveRequestHistoryQuery Create(Guid employeeId, int? year = null)
    {
        return new GetLeaveRequestHistoryQuery
        {
            EmployeeId = employeeId,
            Year = year
        };
    }
}
