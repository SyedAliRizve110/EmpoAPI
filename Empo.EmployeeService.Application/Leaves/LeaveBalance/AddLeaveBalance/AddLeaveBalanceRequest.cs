namespace Empo.EmployeeService.Application.Leaves.LeaveBalance.AddLeaveBalance;

public class AddLeaveBalanceRequest
{
    public Guid EmployeeId { get; set; }
    public int Year { get; set; }
    public List<LeaveBalanceRequestModel> LeaveBalances { get; set; }
}

public class LeaveBalanceRequestModel
{
    public decimal TotalAllocated { get; set; }
    public Guid LeaveTypeId { get; set; }
}