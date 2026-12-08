using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.AuthService.Role.SyncRolePermissions;

public class SyncRolePermissionsCommand : CommandBase<RoleDto>
{
    public Guid RoleId { get; }
    public List<Guid> PermissionIds { get; }

    private SyncRolePermissionsCommand(Guid roleId, List<Guid> permissionIds)
    {
        RoleId = roleId;
        PermissionIds = permissionIds;
    }

    public static SyncRolePermissionsCommand Create(Guid roleId, SyncRolePermissionsRequest? request) =>
        new(roleId, request?.PermissionIds ?? new List<Guid>());
}
