using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.ApproveLeaveRequest;

public class ApproveLeaveRequestCommand : CommandBase<LeaveRequestDto>
{
    public Guid LeaveId { get; set; }

    public static ApproveLeaveRequestCommand Create(Guid leaveId)
    {
        return new ApproveLeaveRequestCommand
        {
            LeaveId = leaveId
        };
    }
}
