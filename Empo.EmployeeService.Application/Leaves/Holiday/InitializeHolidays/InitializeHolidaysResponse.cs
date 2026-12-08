namespace Empo.EmployeeService.Application.Leaves.Holiday.InitializeHolidays;

public class InitializeHolidaysResponse
{
    public int Year { get; set; }
    public int SourceYear { get; set; }
    public int HolidaysCreated { get; set; }
    public string Message { get; set; } = string.Empty;
}
