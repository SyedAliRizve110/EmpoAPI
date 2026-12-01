using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.GetManagerLeaveRequests;

public class GetManagerLeaveRequestsQuery : IQuery<List<LeaveRequestModel>>
{
    public Guid ManagerId { get; private set; }

    public static GetManagerLeaveRequestsQuery Create(Guid managerId)
    {
        return new GetManagerLeaveRequestsQuery
        {
            ManagerId = managerId
        };
    }
}
