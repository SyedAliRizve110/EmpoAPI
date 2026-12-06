using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Attendence.ServiceInterface;

namespace Empo.EmployeeService.Application.Attendence.AttendenceList;

public class AttendanceListQueryHandler : IQueryHandler<AttendanceListQuery, AttendanceListResponse>
{
    public IAttendanceService _service { get; }
    private readonly IUserContextService _userContext;

    public AttendanceListQueryHandler(IAttendanceService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<AttendanceListResponse> Handle(AttendanceListQuery query, CancellationToken cancellationToken)
    {
        var request = query.request ?? new AttendanceListRequest();

        if (!_userContext.HasPermission(EmployeePermissions.AttendanceManageAny))
        {
            var currentEmployeeId = _userContext.GetEmployeeId();
            if (!currentEmployeeId.HasValue)
            {
                throw new ForbiddenException("You do not have permission to view attendance records.");
            }

            if (request.employeeId.HasValue &&
                request.employeeId.Value != Guid.Empty &&
                request.employeeId.Value != currentEmployeeId.Value)
            {
                throw new ForbiddenException("You can only view your own attendance records.");
            }

            request.employeeId = currentEmployeeId.Value;
        }

        return await _service.ListAsync(request);
    }
}
