using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Attendence.Regularization.Models;
using Empo.EmployeeService.Application.Attendence.ServiceInterface;
using Empo.EmployeeService.Application.Common;

namespace Empo.EmployeeService.Application.Attendence.Regularization.RejectRegularization;

public class RejectRegularizationCommandHandler : ICommandHandler<RejectRegularizationCommand, AttendanceRegularizationModel>
{
    private readonly IRegularizationService _regularizationService;
    private readonly IUserContextService _userContext;

    public RejectRegularizationCommandHandler(IRegularizationService regularizationService, IUserContextService userContext)
    {
        _regularizationService = regularizationService;
        _userContext = userContext;
    }

    public async Task<AttendanceRegularizationModel> Handle(RejectRegularizationCommand command, CancellationToken cancellationToken)
    {
        var details = await _regularizationService.GetRegularizationApprovalDetailsAsync(command.RequestId, cancellationToken);
        var reviewerUserId = OwnershipGuard.EnsureCanReviewRegularization(_userContext, details, command.RequestId);

        var rejectionReason = string.IsNullOrWhiteSpace(command.Request?.RejectionReason)
            ? null
            : command.Request.RejectionReason.Trim();

        return await _regularizationService.RejectRegularizationAsync(
            command.RequestId,
            reviewerUserId,
            rejectionReason,
            cancellationToken);
    }
}
