using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.EmployeeBank.Create;

public class CreateEmployeeBankCommandHandler : ICommandHandler<CreateEmployeeBankCommand, EmployeeBankDto>
{
    public IEmployeeBankService _service { get; }
    private readonly IUserContextService _userContext;

    public CreateEmployeeBankCommandHandler(IEmployeeBankService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<EmployeeBankDto> Handle(CreateEmployeeBankCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        OwnershipGuard.EnsureSelfOrPermission(_userContext, request.EmployeeId, EmployeePermissions.EmployeeBankManageAny);

        var isExist = await this._service.IsAccountNumberExistsAsync(request.AccountNumber);
        if (!isExist)
        {
            var bank = await _service.AddEmployeeBank(request);
            return new EmployeeBankDto { Id = bank };
        }
        else
        {
            throw new AlreadyExistsException("Bank Details", "account number", request.AccountNumber);
        }
    }
}
