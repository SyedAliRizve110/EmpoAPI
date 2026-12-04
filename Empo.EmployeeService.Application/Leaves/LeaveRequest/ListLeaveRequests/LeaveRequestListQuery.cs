using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.ListLeaveRequests;

public class LeaveRequestListQuery : IQuery<LeaveRequestListResponse>
{
    public LeaveRequestListRequest Request { get; private set; } = new();

    public static LeaveRequestListQuery Create(LeaveRequestListRequest request)
    {
        return new LeaveRequestListQuery
        {
            Request = request
        };
    }
}
