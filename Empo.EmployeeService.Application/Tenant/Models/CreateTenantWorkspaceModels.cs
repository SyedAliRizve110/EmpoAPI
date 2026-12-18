using Empo.EmployeeService.Application.AuthService;

namespace Empo.EmployeeService.Application.Tenant.Models;

public class CreateTenantWorkspaceModel
{
    public Guid OtpId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Industry { get; set; }
    public string TimeZoneId { get; set; } = "UTC";
    public string AdminFirstName { get; set; } = string.Empty;
    public string AdminLastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime RefreshTokenExpiresAt { get; set; }
}

public class TenantWorkspaceCreatedResult
{
    public UserModel User { get; set; } = null!;
    public List<string> Permissions { get; set; } = new();
}
