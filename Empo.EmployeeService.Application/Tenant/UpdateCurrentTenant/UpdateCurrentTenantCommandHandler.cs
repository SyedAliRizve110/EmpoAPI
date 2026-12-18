using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Tenant.Models;
using Empo.EmployeeService.Application.Tenant.ServiceInterface;

namespace Empo.EmployeeService.Application.Tenant.UpdateCurrentTenant;

public class UpdateCurrentTenantCommandHandler : ICommandHandler<UpdateCurrentTenantCommand, TenantModel>
{
    private readonly ITenantService _tenantService;
    private readonly IUserContextService _userContext;

    public UpdateCurrentTenantCommandHandler(ITenantService tenantService, IUserContextService userContext)
    {
        _tenantService = tenantService;
        _userContext = userContext;
    }

    public async Task<TenantModel> Handle(UpdateCurrentTenantCommand command, CancellationToken cancellationToken)
    {
        var tenantId = _userContext.GetTenantId()
            ?? throw new UnauthorizedAccessException("Tenant identity not found in token.");

        if (string.IsNullOrWhiteSpace(command.Request.Name))
            throw new BadRequestException("Company name is required.");

        return await _tenantService.UpdateTenantAsync(tenantId, command.Request, cancellationToken)
            ?? throw new NotFoundException("Tenant", tenantId);
    }
}
