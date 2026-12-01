using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.RejectLeaveRequest;

public class RejectLeaveRequestCommand : CommandBase<LeaveRequestDto>
{
    public Guid LeaveId { get; set; }
    public string? RejectionReason { get; set; }

    public static RejectLeaveRequestCommand Create(Guid leaveId, RejectLeaveRequestRequest? request)
    {
        return new RejectLeaveRequestCommand
        {
            LeaveId = leaveId,
            RejectionReason = request?.RejectionReason
        };
    }
}
