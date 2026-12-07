using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Employees.EmployeesModel;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Employees.GetByManager;

public class GetEmployeesByManagerQueryHandler : IQueryHandler<GetEmployeesByManagerQuery, List<EmployeeListModel>>
{
    private readonly IEmployeeService _employeeService;
    private readonly IUserContextService _userContext;

    public GetEmployeesByManagerQueryHandler(IEmployeeService employeeService, IUserContextService userContext)
    {
        _employeeService = employeeService;
        _userContext = userContext;
    }

    public Task<List<EmployeeListModel>> Handle(GetEmployeesByManagerQuery request, CancellationToken cancellationToken)
    {
        if (request.ManagerId == Guid.Empty)
            throw new BadRequestException("ManagerId is required.");

        OwnershipGuard.EnsureSelfOrPermission(_userContext, request.ManagerId, EmployeePermissions.EmployeeManageAny);

        return _employeeService.GetByManagerIdAsync(request.ManagerId);
    }
}
