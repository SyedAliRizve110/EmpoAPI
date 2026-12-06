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
        var details = await _service.GetCancelDetailsAsync(command.LeaveId);
        if (details == null)
        {
            throw new NotFoundException("LeaveRequest", command.LeaveId);
        }

        OwnershipGuard.EnsureSelfOrPermission(_userContext, details.EmployeeId, EmployeePermissions.LeaveRequestManageAny);

        if (details.Status == LeaveRequestStatus.Cancelled || details.Status == LeaveRequestStatus.Rejected)
        {
            throw new BadRequestException("Leave request cannot be cancelled.");
        }

        if (details.Status == LeaveRequestStatus.Approved &&
            details.StartDate.Date < DateTime.UtcNow.Date &&
            !_userContext.HasPermission(EmployeePermissions.LeaveRequestManageAny))
        {
            throw new BadRequestException("Cannot cancel an approved leave that has already started.");
        }

        return await _service.CancelAsync(command.LeaveId);
    }
}
