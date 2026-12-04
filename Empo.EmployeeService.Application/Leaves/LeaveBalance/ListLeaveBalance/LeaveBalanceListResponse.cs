namespace Empo.EmployeeService.Application.Leaves.LeaveBalance.ListLeaveBalance;

public class LeaveBalanceListResponse
{
    public List<LeaveBalanceModel> Collection { get; set; } = new();
    public int TotalRecords { get; set; }
}
