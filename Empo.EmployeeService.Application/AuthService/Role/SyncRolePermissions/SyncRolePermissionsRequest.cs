namespace Empo.EmployeeService.Application.AuthService.Role.SyncRolePermissions;

public class SyncRolePermissionsRequest
{
    public List<Guid> PermissionIds { get; set; } = new();
}
