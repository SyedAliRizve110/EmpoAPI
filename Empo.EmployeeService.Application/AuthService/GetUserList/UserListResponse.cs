namespace Empo.EmployeeService.Application.AuthService.GetUserList;

public class UserListResponse
{
    public List<UserListItemModel> Collection { get; set; } = new();
    public long TotalRecords { get; set; }
}

public class UserListItemModel
{
    public Guid UserId { get; set; }
    public Guid? EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public Guid? RoleId { get; set; }
    public string? RoleName { get; set; }
    public bool IsActive { get; set; }
    public bool IsTenantOwner { get; set; }
    public DateTime? LastLoginAt { get; set; }
}
