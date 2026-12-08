using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveType;

public interface ILeaveTypeService
{
    Task<LeaveTypeRequestModel> GetAsyncById(Guid leaveTypeId);
    Task<GetLeaveTypeListResponse> ListAsync(GetLeaveTypeListRequest request);
    Task<LeaveTypeDto> AddAsync(CreateLeaveTypeRequest request);
    Task<LeaveTypeDto> UpdateAsync(LeaveTypeRequestModel request);
    Task<List<LeaveTypeRequestModel>> GetActiveAsync();
    Task<LeaveTypeDto> UpdateStatusAsync(Guid id, bool isActive);
    Task<bool> IsLeaveTypeExistAsync(Guid id);
    Task<bool> IsLeaveTypeNameExistAsync(string name, Guid? excludeId = null);
}
