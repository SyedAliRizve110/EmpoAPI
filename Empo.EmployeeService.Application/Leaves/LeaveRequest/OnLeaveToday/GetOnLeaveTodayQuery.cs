using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.OnLeaveToday;

public class GetOnLeaveTodayQuery : IQuery<List<OnLeaveTodayModel>>
{
    private GetOnLeaveTodayQuery() { }
    public static GetOnLeaveTodayQuery Create() => new();
}
