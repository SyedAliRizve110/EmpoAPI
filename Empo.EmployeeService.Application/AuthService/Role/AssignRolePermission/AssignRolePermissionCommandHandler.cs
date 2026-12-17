using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.AuthService.Role.AssignRolePermission;

public class AssignRolePermissionCommandHandler : ICommandHandler<AssignRolePermissionCommand, RoleDto>
{
    public IRoleService _service { get; }
    public AssignRolePermissionCommandHandler(IRoleService service)
    {
        _service = service;
    }
    public async Task<RoleDto> Handle(AssignRolePermissionCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        var role = await this._service.GetAsync(request.RoleId);
        if (role != null)
        {
            var roleId = await _service.AssignPermission(request);
            return new RoleDto { Id = roleId };
        }
        else
        {
            throw new NotFoundException("Role", "id", request.RoleId);
        }
    }
}
