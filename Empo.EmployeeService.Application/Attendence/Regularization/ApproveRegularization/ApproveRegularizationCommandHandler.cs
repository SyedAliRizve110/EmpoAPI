using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Attendence.ClockOut;
using Empo.EmployeeService.Application.Attendence.Regularization.Models;
using Empo.EmployeeService.Application.Attendence.ServiceInterface;
using Empo.EmployeeService.Application.Common;

namespace Empo.EmployeeService.Application.Attendence.Regularization.ApproveRegularization;

public class ApproveRegularizationCommandHandler : ICommandHandler<ApproveRegularizationCommand, AttendanceRegularizationModel>
{
    private readonly IRegularizationService _regularizationService;
    private readonly IUserContextService _userContext;

    public ApproveRegularizationCommandHandler(IRegularizationService regularizationService, IUserContextService userContext)
    {
        _regularizationService = regularizationService;
        _userContext = userContext;
    }

    public async Task<AttendanceRegularizationModel> Handle(ApproveRegularizationCommand command, CancellationToken cancellationToken)
    {
        var details = await _regularizationService.GetRegularizationApprovalDetailsAsync(command.RequestId, cancellationToken);
        var reviewerUserId = OwnershipGuard.EnsureCanReviewRegularization(_userContext, details, command.RequestId);

        var workedHours = ClockOutCommandHandler.CalculateWorkingHours(
            details!.RequestedClockInTime,
            details.RequestedClockOutTime);

        return await _regularizationService.ApproveRegularizationAsync(
            command.RequestId,
            reviewerUserId,
            workedHours,
            cancellationToken);
    }
}
