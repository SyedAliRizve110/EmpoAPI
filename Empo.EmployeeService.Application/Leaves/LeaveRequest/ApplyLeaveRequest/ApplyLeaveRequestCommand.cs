using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.ApplyLeaveRequest;

public class ApplyLeaveRequestCommand : CommandBase<LeaveRequestDto>
{
    public Guid EmployeeId { get; set; }
    public ApplyLeaveRequestRequest Request { get; set; }

    public static ApplyLeaveRequestCommand Create(Guid employeeId, ApplyLeaveRequestRequest request)
    {
        return new ApplyLeaveRequestCommand
        {
            EmployeeId = employeeId,
            Request = request
        };
    }
}
