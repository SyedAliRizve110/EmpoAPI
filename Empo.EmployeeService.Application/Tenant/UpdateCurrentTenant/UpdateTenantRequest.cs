using System.ComponentModel.DataAnnotations;

namespace Empo.EmployeeService.Application.Tenant.UpdateCurrentTenant;

public class UpdateTenantRequest
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Industry { get; set; }

    [MaxLength(100)]
    public string? TimeZoneId { get; set; }

    public bool IsSetupCompleted { get; set; }
}
