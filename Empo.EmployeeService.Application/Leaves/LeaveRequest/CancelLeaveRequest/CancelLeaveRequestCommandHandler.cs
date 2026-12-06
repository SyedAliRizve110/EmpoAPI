using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Enums;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.CancelLeaveRequest;

public class CancelLeaveRequestCommandHandler : ICommandHandler<CancelLeaveRequestCommand, LeaveRequestDto>
{
    private readonly ILeaveRequestService _service;
    private readonly IUserContextService _userContext;

    public CancelLeaveRequestCommandHandler(ILeaveRequestService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<LeaveRequestDto> Handle(CancelLeaveRequestCommand command, CancellationToken cancellationToken)
    {
        var ownerEmployeeId = await _service.GetEmployeeIdByLeaveIdAsync(command.LeaveId);
        if (!ownerEmployeeId.HasValue)
        {
            throw new NotFoundException("LeaveRequest", command.LeaveId);
        }

        OwnershipGuard.EnsureSelfOrPermission(_userContext, ownerEmployeeId.Value, EmployeePermissions.LeaveRequestManageAny);

        var leaveRequest = await _service.IsLeaveRequesCancelable(command.LeaveId);
        if (!leaveRequest)
        {
            throw new BadRequestException($"Leave request cannot be cancelled");
        }
        return await _service.CancelAsync(command.LeaveId);
    }
}
