using Empo.BuildingBlocks.Infrastructure.Data;

namespace Empo.EmployeeService.Infrastructure.Data.Entities.Tenant;

public class TenantEntity : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Industry { get; set; }
    public string? TimeZoneId { get; set; }
    public bool IsSetupCompleted { get; set; } = false;
    public bool IsActive { get; set; } = true;
}
