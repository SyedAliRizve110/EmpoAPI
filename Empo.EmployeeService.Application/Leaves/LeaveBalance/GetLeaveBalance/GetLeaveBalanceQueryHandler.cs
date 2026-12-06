using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Leaves.LeaveBalance.GetLeaveBalance;

public class GetLeaveBalanceQueryHandler : IQueryHandler<GetLeaveBalanceQuery, List<LeaveBalanceModel>>
{
    private readonly ILeaveBalanceService _service;
    private readonly IEmployeeService _empService;
    private readonly IUserContextService _userContext;

    public GetLeaveBalanceQueryHandler(ILeaveBalanceService service, IEmployeeService empService, IUserContextService userContext)
    {
        _service = service;
        _empService = empService;
        _userContext = userContext;
    }

    public async Task<List<LeaveBalanceModel>> Handle(GetLeaveBalanceQuery query, CancellationToken cancellationToken)
    {
        OwnershipGuard.EnsureSelfOrPermission(_userContext, query.EmployeeId, EmployeePermissions.LeaveBalanceManageAny);

        var employee = await _empService.GetEmployeeDetails(query.EmployeeId);
        if (employee == null)
        {
            throw new NotFoundException("Employee", query.EmployeeId);
        }
        return await _service.GetByEmployeeIdAsync(query.EmployeeId, query.Year);
    }
}
