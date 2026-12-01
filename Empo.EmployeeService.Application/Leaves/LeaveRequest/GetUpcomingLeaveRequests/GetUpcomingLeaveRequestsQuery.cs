using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.GetUpcomingLeaveRequests;

public class GetUpcomingLeaveRequestsQuery : IQuery<List<LeaveRequestModel>>
{
    public Guid EmployeeId { get; private set; }

    public static GetUpcomingLeaveRequestsQuery Create(Guid employeeId)
    {
        return new GetUpcomingLeaveRequestsQuery
        {
            EmployeeId = employeeId
        };
    }
}
