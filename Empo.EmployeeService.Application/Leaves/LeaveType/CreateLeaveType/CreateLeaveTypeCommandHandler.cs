using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveType.CreateLeaveType;

public class CreateLeaveTypeCommandHandler : ICommandHandler<CreateLeaveTypeCommand, LeaveTypeDto>
{
    public ILeaveTypeService _service { get; }
    public CreateLeaveTypeCommandHandler(ILeaveTypeService service)
    {
        _service = service;
    }
    public async Task<LeaveTypeDto> Handle(CreateLeaveTypeCommand command, CancellationToken cancellationToken)
    {
        if (await _service.IsLeaveTypeNameExistAsync(command._request.Name))
        {
            throw new AlreadyExistsException("LeaveType", "Name", command._request.Name);
        }

        return await _service.AddAsync(command._request);
    }
}
