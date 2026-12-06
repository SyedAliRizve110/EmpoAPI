using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;

namespace Empo.EmployeeService.Application.EmployeeBank.Get;

public class GetEmployeeBankQueryHandler : IQueryHandler<GetEmployeeBankQuery, EmployeeBankModel>
{
    public IEmployeeBankService _service { get; }
    private readonly IUserContextService _userContext;

    public GetEmployeeBankQueryHandler(IEmployeeBankService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<EmployeeBankModel> Handle(GetEmployeeBankQuery request, CancellationToken cancellationToken)
    {
        OwnershipGuard.EnsureSelfOrPermission(_userContext, request._employeeId, EmployeePermissions.EmployeeBankManageAny);

        var bank = await _service.GetEmployeeBank(request._employeeId);
        if (bank == null)
        {
            throw new NotFoundException("bank details", request._employeeId);
        }
        return bank;
    }
}
