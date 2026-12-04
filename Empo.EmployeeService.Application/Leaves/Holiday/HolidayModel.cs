namespace Empo.EmployeeService.Application.Leaves.Holiday;

public class HolidayModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
}
