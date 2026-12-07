using Empo.EmployeeService.Application.Enums;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.ApplyLeaveRequest;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.ListLeaveRequests;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.OnLeaveToday;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest;

public interface ILeaveRequestService
{
    Task<LeaveRequestDto> ApplyAsync(ApplyLeaveRequestRequest request, Guid employeeId, decimal numberOfDays);
    Task<LeaveDaysCalculationModel> CalculateWorkingDaysAsync(Guid employeeId, DateTime startDate, DateTime endDate, bool isHalfDay = false);
    Task<List<LeaveRequestModel>> GetUpcomingByEmployeeIdAsync(Guid employeeId);
    Task<List<LeaveRequestModel>> GetHistoryByEmployeeIdAsync(Guid employeeId, int? year = null);
    Task<List<LeaveRequestModel>> GetByManagerIdAsync(Guid managerId);
    Task<LeaveRequestListResponse> ListAsync(LeaveRequestListRequest request);
    Task<LeaveRequestDto> ApproveAsync(Guid leaveId);
    Task<LeaveRequestDto> RejectAsync(Guid leaveId, string? rejectionReason);
    Task<LeaveRequestDto> CancelAsync(Guid leaveId);
    Task<bool> IsLeaveRequestExistAsync(Guid leaveId);
    Task<LeaveApprovalDetails?> GetApprovalDetailsAsync(Guid leaveId);
    Task<LeaveCancelDetails?> GetCancelDetailsAsync(Guid leaveId);
    Task<Guid?> GetEmployeeIdByLeaveIdAsync(Guid leaveId);
    Task<bool> IsLeaveRequesCancelable(Guid leaveId);
    Task<bool> HasOverlappingLeaveRequestAsync(Guid employeeId, DateTime startDate, DateTime endDate);
    Task<List<OnLeaveTodayModel>> GetOnLeaveTodayAsync();
}

public record LeaveApprovalDetails(
    Guid EmployeeId,
    Guid? DepartmentManagerId,
    Guid? BranchManagerId,
    bool IsPending,
    Guid LeaveTypeId,
    string LeaveTypeName,
    bool IsPaidLeave,
    int LeaveYear,
    decimal NumberOfDays);

public record LeaveCancelDetails(Guid EmployeeId, LeaveRequestStatus Status, DateTime StartDate);
