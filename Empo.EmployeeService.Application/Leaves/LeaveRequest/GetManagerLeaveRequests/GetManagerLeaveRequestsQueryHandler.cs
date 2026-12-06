using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.GetManagerLeaveRequests;

public class GetManagerLeaveRequestsQueryHandler : IQueryHandler<GetManagerLeaveRequestsQuery, List<LeaveRequestModel>>
{
    private readonly ILeaveRequestService _service;
    private readonly IEmployeeService _empService;
    private readonly IUserContextService _userContext;

    public GetManagerLeaveRequestsQueryHandler(ILeaveRequestService service, IEmployeeService empService, IUserContextService userContext)
    {
        _service = service;
        _empService = empService;
        _userContext = userContext;
    }

    public async Task<List<LeaveRequestModel>> Handle(GetManagerLeaveRequestsQuery query, CancellationToken cancellationToken)
    {
        OwnershipGuard.EnsureSelfOrPermission(_userContext, query.ManagerId, EmployeePermissions.LeaveRequestManageAny);

        if (!await _empService.IsEmployeeExist(query.ManagerId))
        {
            throw new NotFoundException("Employee", query.ManagerId);
        }
        return await _service.GetByManagerIdAsync(query.ManagerId);
    }
}
