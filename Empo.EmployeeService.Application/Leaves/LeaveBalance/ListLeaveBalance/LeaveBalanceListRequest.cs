using Empo.BuildingBlocks.Application.SharedModels;

namespace Empo.EmployeeService.Application.Leaves.LeaveBalance.ListLeaveBalance;

public class LeaveBalanceListRequest : ModelFilterBase
{
    public int? Year { get; set; }
    public Guid? EmployeeId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? LeaveTypeId { get; set; }
    public string? Search { get; set; }
}
