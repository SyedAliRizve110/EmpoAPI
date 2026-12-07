using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Attendence.ServiceInterface;
using Empo.EmployeeService.Application.Common;

namespace Empo.EmployeeService.Application.Attendence.GetTeamAttendance;

public class GetTeamAttendanceQueryHandler : IQueryHandler<GetTeamAttendanceQuery, List<TeamAttendanceMemberModel>>
{
    private readonly IAttendanceService _service;
    private readonly IUserContextService _userContext;

    public GetTeamAttendanceQueryHandler(
        IAttendanceService service,
        IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public Task<List<TeamAttendanceMemberModel>> Handle(GetTeamAttendanceQuery request, CancellationToken cancellationToken)
    {
        if (request.ManagerId == Guid.Empty)
            throw new BadRequestException("ManagerId is required.");

        OwnershipGuard.EnsureSelfOrPermission(_userContext, request.ManagerId, EmployeePermissions.AttendanceManageAny);

        return _service.GetTeamAttendanceAsync(request.ManagerId, request.Date);
    }
}
