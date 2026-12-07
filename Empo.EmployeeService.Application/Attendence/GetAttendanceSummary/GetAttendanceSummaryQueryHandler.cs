using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Attendence.ServiceInterface;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Attendence.GetAttendanceSummary;

public class GetAttendanceSummaryQueryHandler : IQueryHandler<GetAttendanceSummaryQuery, AttendanceSummaryModel>
{
    private readonly IAttendanceService _service;
    private readonly IEmployeeService _empService;
    private readonly IUserContextService _userContext;

    public GetAttendanceSummaryQueryHandler(
        IAttendanceService service,
        IEmployeeService empService,
        IUserContextService userContext)
    {
        _service = service;
        _empService = empService;
        _userContext = userContext;
    }

    public async Task<AttendanceSummaryModel> Handle(GetAttendanceSummaryQuery request, CancellationToken cancellationToken)
    {
        if (request.EmployeeId == Guid.Empty)
            throw new BadRequestException("EmployeeId is required.");

        if (request.Month < 1 || request.Month > 12)
            throw new BadRequestException("Month must be between 1 and 12.");

        if (request.Year < 2000 || request.Year > 2100)
            throw new BadRequestException("Year must be between 2000 and 2100.");

        OwnershipGuard.EnsureSelfOrPermission(_userContext, request.EmployeeId, EmployeePermissions.AttendanceManageAny);

        if (!await _empService.IsEmployeeExist(request.EmployeeId))
            throw new NotFoundException("Employee", request.EmployeeId);

        return await _service.GetSummaryAsync(request.EmployeeId, request.Year, request.Month);
    }
}
