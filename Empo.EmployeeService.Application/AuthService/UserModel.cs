using Empo.EmployeeService.Application.Employees.EmployeesModel;

namespace Empo.EmployeeService.Application.AuthService;

public class UserModel
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public bool IsSetupCompleted { get; set; } = true;
    public Guid EmployeeId { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public bool EmailConfirmed { get; set; }

    public string PasswordHash { get; set; }

    public string PhoneNumber { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsTenantOwner { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public Guid? RoleId { get; set; }
    public RoleModel Role { get; set; }
    public EmployeeModel Employee { get; set; }
}