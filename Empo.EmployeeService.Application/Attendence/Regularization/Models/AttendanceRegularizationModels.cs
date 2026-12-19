using Empo.EmployeeService.Application.Enums;

namespace Empo.EmployeeService.Application.Attendence.Regularization.Models;

public class AttendanceRegularizationModel
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public string? BranchName { get; set; }
    public Guid? AttendanceId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly? OriginalClockInTime { get; set; }
    public TimeOnly? OriginalClockOutTime { get; set; }
    public TimeOnly RequestedClockInTime { get; set; }
    public TimeOnly RequestedClockOutTime { get; set; }
    public double CalculatedWorkedHours { get; set; }
    public string Reason { get; set; } = string.Empty;
    public RegularizationRequestStatus Status { get; set; }
    public Guid? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime DateCreated { get; set; }
}

public class CreateRegularizationModel
{
    public Guid EmployeeId { get; set; }
    public Guid? AttendanceId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly RequestedClockInTime { get; set; }
    public TimeOnly RequestedClockOutTime { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class RegularizationValidationContext
{
    public bool EmployeeExists { get; set; }
    public DateOnly TenantToday { get; set; }
    public DateOnly? EmployeeStartDate { get; set; }
    public RegularizationAttendanceSnapshot? TargetAttendance { get; set; }
    public bool HasApprovedFullDayLeaveOnDate { get; set; }
    public bool HasPendingRegularizationOnDate { get; set; }
}

public class RegularizationAttendanceSnapshot
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public DateOnly Date { get; set; }
    public AttendanceSessionStatus Status { get; set; }
}

public class RegularizationApprovalDetails
{
    public Guid RequestId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid? DepartmentManagerId { get; set; }
    public Guid? BranchManagerId { get; set; }
    public RegularizationRequestStatus Status { get; set; }
    public TimeOnly RequestedClockInTime { get; set; }
    public TimeOnly RequestedClockOutTime { get; set; }
}
