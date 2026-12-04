using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveType.UpdateLeaveTypeStatus;

public class UpdateLeaveTypeStatusCommandHandler : ICommandHandler<UpdateLeaveTypeStatusCommand, LeaveTypeDto>
{
    private readonly ILeaveTypeService _service;

    public UpdateLeaveTypeStatusCommandHandler(ILeaveTypeService service)
    {
        _service = service;
    }

    public async Task<LeaveTypeDto> Handle(UpdateLeaveTypeStatusCommand command, CancellationToken cancellationToken)
    {
        if (command.LeaveTypeId == Guid.Empty)
        {
            throw new BadRequestException("LeaveType Id is required.");
        }

        if (!await _service.IsLeaveTypeExistAsync(command.LeaveTypeId))
        {
            throw new NotFoundException("LeaveType", command.LeaveTypeId);
        }

        return await _service.UpdateStatusAsync(command.LeaveTypeId, command.IsActive);
    }
}
