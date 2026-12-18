using Empo.BuildingBlocks.Infrastructure.Data;

namespace Empo.EmployeeService.Infrastructure.Data.Entities.Leave;

public class LeaveTypeEntity : TenantEntityBase
{
    public string Name { get; set; }
    public int DefaultDaysPerYear { get; set; }
    public bool IsPaid { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<EmployeeLeaveBalanceEntity> EmployeeLeaveBalances { get; set; }
}
