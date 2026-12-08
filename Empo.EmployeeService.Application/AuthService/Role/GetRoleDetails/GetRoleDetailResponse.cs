using Empo.EmployeeService.Application.AuthService.Permission.PermissionList;

namespace Empo.EmployeeService.Application.AuthService.Role.GetRoleDetails;

public class GetRoleDetailResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<PermissionResponseModel> Permissions { get; set; } = new();
}
