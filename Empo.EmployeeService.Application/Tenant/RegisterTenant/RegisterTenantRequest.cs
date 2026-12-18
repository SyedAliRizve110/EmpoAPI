using System.ComponentModel.DataAnnotations;

namespace Empo.EmployeeService.Application.Tenant.RegisterTenant;

public class RegisterTenantRequest
{
    [Required]
    [MaxLength(150)]
    public string CompanyName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Slug { get; set; }

    [Required]
    [MaxLength(100)]
    public string AdminFirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string AdminLastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string Otp { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Phone { get; set; }

    [MaxLength(100)]
    public string? Industry { get; set; }

    [MaxLength(100)]
    public string? TimeZoneId { get; set; }
}
