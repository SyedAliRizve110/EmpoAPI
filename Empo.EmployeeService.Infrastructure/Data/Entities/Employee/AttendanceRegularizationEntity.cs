using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.EmployeeService.Application.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Empo.EmployeeService.Infrastructure.Data.Entities.Employee;

public class AttendanceRegularizationEntity : TenantEntityBase
{
    [ForeignKey(nameof(Employee))]
    public Guid EmployeeId { get; set; }
    public EmployeeEntity Employee { get; set; } = null!;

    [ForeignKey(nameof(Attendance))]
    public Guid? AttendanceId { get; set; }
    public EmployeeAttendanceEntity? Attendance { get; set; }

    public DateOnly Date { get; set; }
    public TimeOnly RequestedClockInTime { get; set; }
    public TimeOnly RequestedClockOutTime { get; set; }

    [Required]
    [MaxLength(500)]
    public string Reason { get; set; } = string.Empty;

    public RegularizationRequestStatus Status { get; set; } = RegularizationRequestStatus.Pending;

    public Guid? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }

    [MaxLength(500)]
    public string? RejectionReason { get; set; }
}
