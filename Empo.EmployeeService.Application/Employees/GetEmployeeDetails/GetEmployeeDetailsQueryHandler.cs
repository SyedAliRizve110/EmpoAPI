using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Employees.EmployeesModel;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Employees.GetEmployeeDetails;

public class GetEmployeeDetailsQueryHandler : IQueryHandler<GetEmployeeDetailsQuery, EmployeeListModel>
{
    public IEmployeeService _service { get; }
    private readonly IUserContextService _userContext;

    public GetEmployeeDetailsQueryHandler(IEmployeeService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<EmployeeListModel> Handle(GetEmployeeDetailsQuery request, CancellationToken cancellationToken)
    {
        OwnershipGuard.EnsureSelfOrPermission(_userContext, request._employeeId, EmployeePermissions.EmployeeManageAny);

        var employee = await _service.GetEmployeeDetails(request._employeeId);
        if (employee == null)
        {
            throw new NotFoundException("Employee", request._employeeId);
        }
        return employee;
    }
}
