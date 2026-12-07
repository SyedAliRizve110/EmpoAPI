namespace Empo.EmployeeService.Application.Attendence.GetAttendanceSummary;

public class AttendanceSummaryModel
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int WorkingDaysInMonth { get; set; }
    public int PresentDays { get; set; }
    public double TotalWorkedHours { get; set; }
    public double AvgHoursPerDay { get; set; }
    public int MissedClockOuts { get; set; }
    public decimal ApprovedLeaveDays { get; set; }
    public int HolidayCount { get; set; }
}
