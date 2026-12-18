namespace Empo.EmployeeService.Application.Tenant.Models;

public class TenantModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Industry { get; set; }
    public string? TimeZoneId { get; set; }
    public bool IsSetupCompleted { get; set; }
    public bool IsActive { get; set; }
    public DateTime DateCreated { get; set; }
}
