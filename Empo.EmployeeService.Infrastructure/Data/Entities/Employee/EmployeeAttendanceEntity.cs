using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.EmployeeService.Application.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Empo.EmployeeService.Infrastructure.Data.Entities.Employee;

public class EmployeeAttendanceEntity : TenantEntityBase
{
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
    public bool IsAutoClockedOut { get; set; } = false;
    public DateTime? AutoClockedOutAtUtc { get; set; }
    public bool IsRegularized { get; set; } = false;

    [ForeignKey("Employee")]
    public Guid EmployeeId { get; set; }
    public EmployeeEntity Employee { get; set; }
    public EmployeeAttendanceEntity()
    {

    }
}