using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.OnLeaveToday;

public class GetOnLeaveTodayQueryHandler : IQueryHandler<GetOnLeaveTodayQuery, List<OnLeaveTodayModel>>
{
    private readonly ILeaveRequestService _leaveRequestService;

    public GetOnLeaveTodayQueryHandler(ILeaveRequestService leaveRequestService)
    {
        _leaveRequestService = leaveRequestService;
    }

    public Task<List<OnLeaveTodayModel>> Handle(GetOnLeaveTodayQuery request, CancellationToken cancellationToken)
    {
        return _leaveRequestService.GetOnLeaveTodayAsync();
    }
}
