using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.RejectLeaveRequest;

public class RejectLeaveRequestCommandHandler : ICommandHandler<RejectLeaveRequestCommand, LeaveRequestDto>
{
    private readonly ILeaveRequestService _service;

    public RejectLeaveRequestCommandHandler(ILeaveRequestService service)
    {
        _service = service;
    }

    public async Task<LeaveRequestDto> Handle(RejectLeaveRequestCommand command, CancellationToken cancellationToken)
    {
        if (!await _service.IsLeaveRequestExistAsync(command.LeaveId))
        {
            throw new BadRequestException($"Leave request with ID {command.LeaveId} does not exist or is not pending.");
        }
        return await _service.RejectAsync(command.LeaveId, command.RejectionReason);
    }
}
