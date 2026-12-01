using Empo.EmployeeService.Application.Department.AddDepartmentEmployee;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.AddLeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.AdjustLeaveBalance;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveBalance;

public interface ILeaveBalanceService
{
    Task<List<LeaveBalanceModel>> GetByEmployeeIdAsync(Guid employeeId, int? year = null);
    Task<LeaveBalanceDto> AdjustAsync(AdjustLeaveBalanceRequest request);
    Task<bool> AddLeaveBalance(AddLeaveBalanceRequest requesst);
    Task<bool> IsLeaveBalanceTypeExist(Guid employeeId, int year, List<Guid> leaveTypeIds);
}
