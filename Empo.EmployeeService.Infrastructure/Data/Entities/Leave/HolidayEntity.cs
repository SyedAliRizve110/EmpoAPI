using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.EmployeeService.Application.Enums;
using System.ComponentModel.DataAnnotations;

namespace Empo.EmployeeService.Infrastructure.Data.Entities.Leave;

public class HolidayEntity : TenantEntityBase
{
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }
    public DateOnly Date { get; set; }
    public HolidayType Type { get; set; } = HolidayType.Public;
    public bool IsRecurring { get; set; }
}
