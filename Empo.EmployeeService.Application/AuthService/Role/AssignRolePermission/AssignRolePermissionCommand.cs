using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.AuthService.Role.AssignRolePermission;

public class AssignRolePermissionCommand : CommandBase<RoleDto>
{
    public AssignRolePermissionRequest _request { get; set; }
    public static AssignRolePermissionCommand Update(AssignRolePermissionRequest request)
    {
        return new AssignRolePermissionCommand
        {
            _request = request
        };
    }
}
