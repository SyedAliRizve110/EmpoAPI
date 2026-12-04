using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveType.UpdateLeaveTypeStatus;

public class UpdateLeaveTypeStatusCommand : CommandBase<LeaveTypeDto>
{
    public Guid LeaveTypeId { get; set; }
    public bool IsActive { get; set; }

    public static UpdateLeaveTypeStatusCommand Create(Guid leaveTypeId, UpdateLeaveTypeStatusRequest request)
    {
        return new UpdateLeaveTypeStatusCommand
        {
            LeaveTypeId = leaveTypeId,
            IsActive = request.IsActive
        };
    }
}
