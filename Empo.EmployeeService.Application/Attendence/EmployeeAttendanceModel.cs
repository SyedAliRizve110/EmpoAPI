using Empo.EmployeeService.Application.Enums;

namespace Empo.EmployeeService.Application.Attendence;

public class EmployeeAttendanceModel
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly ClockInTime { get; set; }
    public TimeOnly ClockOutTime { get; set; }
    public double WorkedHours { get; set; }
    public AttendanceSessionStatus Status { get; set; }
    public string? ClockInIP { get; set; }
    public string? ClockOutIP { get; set; }
    public string? ClockInDevice { get; set; }
    public string? ClockOutDevice { get; set; }
    public double? ClockInLatitude { get; set; }
    public double? ClockInLongitude { get; set; }
    public double? ClockOutLatitude { get; set; }
    public double? ClockOutLongitude { get; set; }
    public bool IsAutoClockedOut { get; set; }
    public bool IsRegularized { get; set; }
    public Guid? RegularizationRequestId { get; set; }
    public RegularizationRequestStatus? RegularizationStatus { get; set; }
    public string? RegularizationRejectionReason { get; set; }
    public TimeOnly? RequestedClockInTime { get; set; }
    public TimeOnly? RequestedClockOutTime { get; set; }
}
