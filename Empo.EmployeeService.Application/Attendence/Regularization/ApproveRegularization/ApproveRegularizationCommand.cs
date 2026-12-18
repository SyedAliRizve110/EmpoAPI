using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Attendence.Regularization.Models;

namespace Empo.EmployeeService.Application.Attendence.Regularization.ApproveRegularization;

public class ApproveRegularizationCommand : CommandBase<AttendanceRegularizationModel>
{
    public Guid RequestId { get; }

    private ApproveRegularizationCommand(Guid requestId)
    {
        RequestId = requestId;
    }

    public static ApproveRegularizationCommand Create(Guid requestId)
        => new(requestId);
}
