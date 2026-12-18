using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Employees.UpdateStatus;

public class UpdateEmployeeStatusCommandHandler : ICommandHandler<UpdateEmployeeStatusCommand, bool>
{
    private readonly IEmployeeService _employeeService;
    private readonly IUserContextService _userContext;

    public UpdateEmployeeStatusCommandHandler(IEmployeeService employeeService, IUserContextService userContext)
    {
        _employeeService = employeeService;
        _userContext = userContext;
    }

    public async Task<bool> Handle(UpdateEmployeeStatusCommand request, CancellationToken cancellationToken)
    {
        if (!_userContext.HasPermission(EmployeePermissions.EmployeeManageAny))
            throw new ForbiddenException("You do not have permission to update employee status.");

        if (request.EmployeeId == Guid.Empty)
            throw new BadRequestException("EmployeeId is required.");

        if (_userContext.GetEmployeeId() == request.EmployeeId && !request.IsActive)
            throw new BadRequestException("You cannot deactivate your own account.");

        if (!await _employeeService.IsEmployeeExist(request.EmployeeId))
            throw new NotFoundException("Employee", request.EmployeeId);

        await _employeeService.UpdateStatusAsync(request.EmployeeId, request.IsActive);
        return true;
    }
}
