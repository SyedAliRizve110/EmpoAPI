using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.RejectLeaveRequest;

public class RejectLeaveRequestCommandHandler : ICommandHandler<RejectLeaveRequestCommand, LeaveRequestDto>
{
    private readonly ILeaveRequestService _service;
    private readonly IUserContextService _userContext;

    public RejectLeaveRequestCommandHandler(ILeaveRequestService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<LeaveRequestDto> Handle(RejectLeaveRequestCommand command, CancellationToken cancellationToken)
    {
        var context = await _service.GetApprovalContextAsync(command.LeaveId);
        OwnershipGuard.EnsureCanApproveOrReject(_userContext, context, command.LeaveId);
        return await _service.RejectAsync(command.LeaveId, command.RejectionReason);
    }
}
