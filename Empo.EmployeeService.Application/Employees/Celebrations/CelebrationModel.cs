namespace Empo.EmployeeService.Application.Employees.Celebrations;

public class CelebrationModel
{
    public Guid EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public string EventType { get; set; } = string.Empty; // "Birthday" | "WorkAnniversary"
    public DateOnly EventDate { get; set; }
    public int? YearsOfService { get; set; }
}
