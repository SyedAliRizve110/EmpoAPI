using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Employees.UpdateStatus;

public class UpdateEmployeeStatusCommandHandler : ICommandHandler<UpdateEmployeeStatusCommand, bool>
{
    private readonly IEmployeeService _employeeService;

    public UpdateEmployeeStatusCommandHandler(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public async Task<bool> Handle(UpdateEmployeeStatusCommand request, CancellationToken cancellationToken)
    {
        if (request.EmployeeId == Guid.Empty)
            throw new BadRequestException("EmployeeId is required.");

        if (!await _employeeService.IsEmployeeExist(request.EmployeeId))
            throw new NotFoundException("Employee", request.EmployeeId);

        await _employeeService.UpdateStatusAsync(request.EmployeeId, request.IsActive);
        return true;
    }
}
