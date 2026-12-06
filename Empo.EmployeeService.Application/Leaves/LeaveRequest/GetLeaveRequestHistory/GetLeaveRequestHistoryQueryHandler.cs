using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.GetLeaveRequestHistory;

public class GetLeaveRequestHistoryQueryHandler : IQueryHandler<GetLeaveRequestHistoryQuery, List<LeaveRequestModel>>
{
    private readonly ILeaveRequestService _service;
    private readonly IEmployeeService _empService;
    private readonly IUserContextService _userContext;

    public GetLeaveRequestHistoryQueryHandler(ILeaveRequestService service, IEmployeeService empService, IUserContextService userContext)
    {
        _service = service;
        _empService = empService;
        _userContext = userContext;
    }

    public async Task<List<LeaveRequestModel>> Handle(GetLeaveRequestHistoryQuery query, CancellationToken cancellationToken)
    {
        OwnershipGuard.EnsureSelfOrPermission(_userContext, query.EmployeeId, EmployeePermissions.LeaveRequestManageAny);

        if (!await _empService.IsEmployeeExist(query.EmployeeId))
        {
            throw new NotFoundException("Employee", query.EmployeeId);
        }
        return await _service.GetHistoryByEmployeeIdAsync(query.EmployeeId, query.Year);
    }
}
