using System.ComponentModel.DataAnnotations;

namespace Empo.EmployeeService.Application.Tenant.RequestRegistrationOtp;

public class RequestTenantRegistrationOtpRequest
{
    [Required]
    [MaxLength(150)]
    public string CompanyName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Slug { get; set; }

    [Required]
    [MaxLength(100)]
    public string AdminFirstName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;
}
