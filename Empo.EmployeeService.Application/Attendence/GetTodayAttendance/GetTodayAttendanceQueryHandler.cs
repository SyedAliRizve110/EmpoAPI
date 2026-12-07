using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Attendence.ServiceInterface;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Attendence.GetTodayAttendance;

public class GetTodayAttendanceQueryHandler : IQueryHandler<GetTodayAttendanceQuery, List<EmployeeAttendanceModel>>
{
    private readonly IAttendanceService _service;
    private readonly IEmployeeService _empService;
    private readonly IUserContextService _userContext;

    public GetTodayAttendanceQueryHandler(
        IAttendanceService service,
        IEmployeeService empService,
        IUserContextService userContext)
    {
        _service = service;
        _empService = empService;
        _userContext = userContext;
    }

    public async Task<List<EmployeeAttendanceModel>> Handle(GetTodayAttendanceQuery query, CancellationToken cancellationToken)
    {
        if (query.EmployeeId == Guid.Empty)
        {
            throw new BadRequestException("EmployeeId is required.");
        }

        OwnershipGuard.EnsureSelfOrPermission(_userContext, query.EmployeeId, EmployeePermissions.AttendanceManageAny);

        if (!await _empService.IsEmployeeExist(query.EmployeeId))
        {
            throw new NotFoundException("Employee", query.EmployeeId);
        }

        return await _service.GetTodaySessionAsync(query.EmployeeId);
    }
}
