using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveType.UpdateLeaveType;

public class UpdateLeaveTypeCommandHandler : ICommandHandler<UpdateLeaveTypeCommand, LeaveTypeDto>
{
    public ILeaveTypeService _service { get; }

    public UpdateLeaveTypeCommandHandler(ILeaveTypeService service)
    {
        _service = service;
    }

    public async Task<LeaveTypeDto> Handle(UpdateLeaveTypeCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        if (request.Id == Guid.Empty)
        {
            throw new BadRequestException("LeaveType Id is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new BadRequestException("LeaveType Name is required.");
        }

        var existing = await _service.GetAsyncById(request.Id);
        if (existing == null)
        {
            throw new NotFoundException("LeaveType", request.Id);
        }

        if (await _service.IsLeaveTypeNameExistAsync(request.Name, request.Id))
        {
            throw new AlreadyExistsException("LeaveType", "Name", request.Name);
        }

        return await _service.UpdateAsync(request);
    }
}
