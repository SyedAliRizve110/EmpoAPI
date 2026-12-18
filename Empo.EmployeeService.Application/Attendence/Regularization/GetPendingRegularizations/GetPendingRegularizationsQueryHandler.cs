using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Attendence.Regularization.Models;
using Empo.EmployeeService.Application.Attendence.ServiceInterface;

namespace Empo.EmployeeService.Application.Attendence.Regularization.GetPendingRegularizations;

public class GetPendingRegularizationsQueryHandler : IQueryHandler<GetPendingRegularizationsQuery, List<AttendanceRegularizationModel>>
{
    private readonly IRegularizationService _regularizationService;
    private readonly IUserContextService _userContext;

    public GetPendingRegularizationsQueryHandler(IRegularizationService regularizationService, IUserContextService userContext)
    {
        _regularizationService = regularizationService;
        _userContext = userContext;
    }

    public Task<List<AttendanceRegularizationModel>> Handle(GetPendingRegularizationsQuery request, CancellationToken cancellationToken)
    {
        var managerEmployeeId = _userContext.GetEmployeeId();
        var includeAllTeams = _userContext.HasPermission(EmployeePermissions.AttendanceManage)
            || _userContext.HasPermission(EmployeePermissions.LeaveManage);

        if (!includeAllTeams && !managerEmployeeId.HasValue)
            return Task.FromResult(new List<AttendanceRegularizationModel>());

        return _regularizationService.GetPendingRegularizationsAsync(managerEmployeeId, includeAllTeams, cancellationToken);
    }
}
