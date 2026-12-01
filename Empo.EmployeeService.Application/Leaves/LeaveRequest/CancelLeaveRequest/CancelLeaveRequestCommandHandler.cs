using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Enums;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.CancelLeaveRequest;

public class CancelLeaveRequestCommandHandler : ICommandHandler<CancelLeaveRequestCommand, LeaveRequestDto>
{
    private readonly ILeaveRequestService _service;

    public CancelLeaveRequestCommandHandler(ILeaveRequestService service)
    {
        _service = service;
    }

    public async Task<LeaveRequestDto> Handle(CancelLeaveRequestCommand command, CancellationToken cancellationToken)
    {
        var leaveRequest = await _service.IsLeaveRequesCancelable(command.LeaveId);
        if (!leaveRequest)
        {
            throw new BadRequestException($"Leave request cannot be cancelled");
        }
        return await _service.CancelAsync(command.LeaveId);
    }
}
