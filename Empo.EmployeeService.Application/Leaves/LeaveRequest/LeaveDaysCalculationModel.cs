namespace Empo.EmployeeService.Application.Leaves.LeaveRequest;

public class LeaveDaysCalculationModel
{
    public int CalendarDays { get; set; }
    public int WeekendDays { get; set; }
    public int HolidayDays { get; set; }
    public decimal WorkingDays { get; set; }
}
