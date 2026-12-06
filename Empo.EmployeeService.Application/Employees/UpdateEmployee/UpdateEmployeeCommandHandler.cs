using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Employees.ServiceInterface;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Employees.UpdateEmployee;

public class UpdateEmployeeCommandHandler : ICommandHandler<UpdateEmployeeCommand, EmployeeDto>
{
    public IEmployeeService _service { get; }
    private readonly IUserContextService _userContext;

    public UpdateEmployeeCommandHandler(IEmployeeService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<EmployeeDto> Handle(UpdateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        if (request == null || request.Id == Guid.Empty)
        {
            throw new BadRequestException("Employee Id is required.");
        }

        OwnershipGuard.EnsureSelfOrPermission(_userContext, request.Id, EmployeePermissions.EmployeeManageAny);

        var emp = await this._service.GetEmployeeDetails(request.Id);
        if (emp == null)
        {
            throw new NotFoundException("Employee", request.Id);
        }

        var _emp = await _service.UpdateEmployee(request);
        return new EmployeeDto { Id = _emp };
    }
}