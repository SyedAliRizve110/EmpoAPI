namespace Empo.EmployeeService.Application.Attendence.GetTeamAttendance;

public class TeamAttendanceMemberModel
{
    public Guid EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? DesignationName { get; set; }
    public string? DepartmentName { get; set; }
    public string Status { get; set; } = "NotClockedIn";
    public TimeOnly? ClockInTime { get; set; }
    public TimeOnly? ClockOutTime { get; set; }
    public double? WorkedHours { get; set; }
}
