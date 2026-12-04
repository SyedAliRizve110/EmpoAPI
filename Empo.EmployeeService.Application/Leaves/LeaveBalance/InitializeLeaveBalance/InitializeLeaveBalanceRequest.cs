using System.ComponentModel.DataAnnotations;

namespace Empo.EmployeeService.Application.Leaves.LeaveBalance.InitializeLeaveBalance;

public class InitializeLeaveBalanceRequest
{
    [Range(2000, 2100, ErrorMessage = "Year must be between 2000 and 2100.")]
    public int Year { get; set; }

    public List<Guid>? LeaveTypeIds { get; set; }

    public Guid? DepartmentId { get; set; }

    public Guid? BranchId { get; set; }
}
