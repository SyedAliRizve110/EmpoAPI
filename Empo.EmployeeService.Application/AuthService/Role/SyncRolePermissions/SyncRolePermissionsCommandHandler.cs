using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.AuthService.Role.SyncRolePermissions;

public class SyncRolePermissionsCommandHandler : ICommandHandler<SyncRolePermissionsCommand, RoleDto>
{
    private readonly IRoleService _roleService;

    public SyncRolePermissionsCommandHandler(IRoleService roleService)
    {
        _roleService = roleService;
    }

    public async Task<RoleDto> Handle(SyncRolePermissionsCommand request, CancellationToken cancellationToken)
    {
        if (request.RoleId == Guid.Empty)
            throw new BadRequestException("RoleId is required.");

        var roleId = await _roleService.SyncPermissionsAsync(request.RoleId, request.PermissionIds);
        return new RoleDto { Id = roleId };
    }
}
