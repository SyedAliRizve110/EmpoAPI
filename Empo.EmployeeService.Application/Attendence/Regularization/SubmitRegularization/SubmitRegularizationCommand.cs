using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Attendence.Regularization.Models;

namespace Empo.EmployeeService.Application.Attendence.Regularization.SubmitRegularization;

public class SubmitRegularizationCommand : CommandBase<AttendanceRegularizationModel>
{
    public SubmitRegularizationRequest Request { get; }

    private SubmitRegularizationCommand(SubmitRegularizationRequest request)
    {
        Request = request;
    }

    public static SubmitRegularizationCommand Create(SubmitRegularizationRequest request) => new(request);
}
