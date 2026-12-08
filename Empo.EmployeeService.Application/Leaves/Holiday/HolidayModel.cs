using Empo.EmployeeService.Application.Enums;

namespace Empo.EmployeeService.Application.Leaves.Holiday;

public class HolidayModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public string? Description { get; set; }
    public HolidayType Type { get; set; } = HolidayType.Public;
    public bool IsRecurring { get; set; }
}

