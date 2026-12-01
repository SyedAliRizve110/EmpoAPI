using Empo.EmployeeService.Application.Enums;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest;

public class LeaveRequestModel
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public Guid LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal NumberOfDays { get; set; }
    public string? Reason { get; set; }
    public LeaveRequestStatus Status { get; set; }
    public string StatusName => Status.ToString();
    public DateTime AppliedAt { get; set; }
    public Guid? ApprovedByUserId { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? RejectionReason { get; set; }
    public string? DepartmentName { get; set; }
    public string? BranchName { get; set; }
}
