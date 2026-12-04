using Empo.BuildingBlocks.Application.SharedModels;
using Empo.EmployeeService.Application.Enums;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.ListLeaveRequests;

public class LeaveRequestListRequest : ModelFilterBase
{
    public LeaveRequestStatus? Status { get; set; }
    public Guid? EmployeeId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? LeaveTypeId { get; set; }
    public int? Year { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? Search { get; set; }
}
