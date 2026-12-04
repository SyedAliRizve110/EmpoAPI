using Empo.EmployeeService.Application.Leaves.LeaveBalance.AddLeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.AdjustLeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.InitializeLeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.ListLeaveBalance;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveBalance;

public interface ILeaveBalanceService
{
    Task<List<LeaveBalanceModel>> GetByEmployeeIdAsync(Guid employeeId, int? year = null);
    Task<LeaveBalanceDto> AdjustAsync(AdjustLeaveBalanceRequest request);
    Task<bool> AddLeaveBalance(AddLeaveBalanceRequest requesst);
    Task<bool> IsLeaveBalanceTypeExist(Guid employeeId, int year, List<Guid> leaveTypeIds);
    Task<bool> IsYearInitializedAsync(int year);
    Task<InitializeLeaveBalanceResponse> InitializeYearBalancesAsync(InitializeLeaveBalanceRequest request);
    Task<LeaveBalanceListResponse> ListAsync(LeaveBalanceListRequest request);
}
