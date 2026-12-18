using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Tenant.Models;
using Empo.EmployeeService.Application.Tenant.ServiceInterface;

namespace Empo.EmployeeService.Application.Tenant.GetCurrentTenant;

public class GetCurrentTenantQueryHandler : IQueryHandler<GetCurrentTenantQuery, TenantModel>
{
    private readonly ITenantService _tenantService;
    private readonly IUserContextService _userContext;

    public GetCurrentTenantQueryHandler(ITenantService tenantService, IUserContextService userContext)
    {
        _tenantService = tenantService;
        _userContext = userContext;
    }

    public async Task<TenantModel> Handle(GetCurrentTenantQuery query, CancellationToken cancellationToken)
    {
        var tenantId = _userContext.GetTenantId()
            ?? throw new UnauthorizedAccessException("Tenant identity not found in token.");

        return await _tenantService.GetTenantByIdAsync(tenantId, cancellationToken)
            ?? throw new NotFoundException("Tenant", tenantId);
    }
}
