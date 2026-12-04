using Empo.BuildingBlocks.Infrastructure.Data;

namespace Empo.EmployeeService.Infrastructure.Data.Entities.Leave;

public class HolidayEntity : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
}
