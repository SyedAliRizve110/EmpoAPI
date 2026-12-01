using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.CancelLeaveRequest;

public class CancelLeaveRequestCommand : CommandBase<LeaveRequestDto>
{
    public Guid LeaveId { get; set; }

    public static CancelLeaveRequestCommand Create(Guid leaveId)
    {
        return new CancelLeaveRequestCommand
        {
            LeaveId = leaveId
        };
    }
}
