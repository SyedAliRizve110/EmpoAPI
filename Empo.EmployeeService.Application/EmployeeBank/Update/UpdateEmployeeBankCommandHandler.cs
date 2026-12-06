using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.EmployeeBank.Update;

public class UpdateEmployeeBankCommandHandler : ICommandHandler<UpdateEmployeeBankCommand, EmployeeBankDto>
{
    public IEmployeeBankService _service { get; }
    private readonly IUserContextService _userContext;

    public UpdateEmployeeBankCommandHandler(IEmployeeBankService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<EmployeeBankDto> Handle(UpdateEmployeeBankCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        OwnershipGuard.EnsureSelfOrPermission(_userContext, request.EmployeeId, EmployeePermissions.EmployeeBankManageAny);

        var bank = await this._service.GetEmployeeBank(request.EmployeeId);
        if (bank == null || bank.Id != request.Id)
        {
            throw new NotFoundException("Bank", request.EmployeeId);
        }
        else
        {
            var _bank = await _service.UpdateEmployeeBank(request);
            return new EmployeeBankDto { Id = _bank };
        }
    }
}
