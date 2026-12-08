using Empo.EmployeeService.Application.Enums;
using System.ComponentModel.DataAnnotations;

namespace Empo.EmployeeService.Application.Leaves.Holiday.UpdateHoliday;

public class UpdateHolidayRequest
{
    [Required(ErrorMessage = "Id is required")]
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date is required")]
    public DateOnly Date { get; set; }

    public string? Description { get; set; }
    public HolidayType Type { get; set; } = HolidayType.Public;
    public bool IsRecurring { get; set; }
}
