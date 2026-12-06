using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Leaves.LeaveBalance;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.ApproveLeaveRequest;

public class ApproveLeaveRequestCommandHandler : ICommandHandler<ApproveLeaveRequestCommand, LeaveRequestDto>
{
    private readonly ILeaveRequestService _service;
    private readonly ILeaveBalanceService _leaveBalanceService;
    private readonly IUserContextService _userContext;

    public ApproveLeaveRequestCommandHandler(
        ILeaveRequestService service,
        ILeaveBalanceService leaveBalanceService,
        IUserContextService userContext)
    {
        _service = service;
        _leaveBalanceService = leaveBalanceService;
        _userContext = userContext;
    }

    public async Task<LeaveRequestDto> Handle(ApproveLeaveRequestCommand command, CancellationToken cancellationToken)
    {
        var details = await _service.GetApprovalDetailsAsync(command.LeaveId);
        OwnershipGuard.EnsureCanApproveOrReject(_userContext, details, command.LeaveId);

        if (details!.IsPaidLeave)
        {
            var balances = await _leaveBalanceService.GetByEmployeeIdAsync(details.EmployeeId, details.LeaveYear);
            var balance = balances.FirstOrDefault(b => b.LeaveTypeId == details.LeaveTypeId);

            if (balance == null)
            {
                throw new BadRequestException($"No leave balance allocated for '{details.LeaveTypeName}' in year {details.LeaveYear}.");
            }

            if (balance.Available < details.NumberOfDays)
            {
                throw new BadRequestException($"Insufficient leave balance. Available: {balance.Available}, Requested: {details.NumberOfDays}.");
            }
        }

        return await _service.ApproveAsync(command.LeaveId);
    }
}
