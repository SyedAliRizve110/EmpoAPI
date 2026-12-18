using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Attendence.Regularization.Models;

namespace Empo.EmployeeService.Application.Attendence.Regularization.RejectRegularization;

public class RejectRegularizationCommand : CommandBase<AttendanceRegularizationModel>
{
    public Guid RequestId { get; }
    public RejectRegularizationRequest? Request { get; }

    private RejectRegularizationCommand(Guid requestId, RejectRegularizationRequest? request)
    {
        RequestId = requestId;
        Request = request;
    }

    public static RejectRegularizationCommand Create(Guid requestId, RejectRegularizationRequest? request)
        => new(requestId, request);
}
