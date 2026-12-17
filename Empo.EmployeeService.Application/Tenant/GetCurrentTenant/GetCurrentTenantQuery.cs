using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Tenant.Models;

namespace Empo.EmployeeService.Application.Tenant.GetCurrentTenant;

public class GetCurrentTenantQuery : IQuery<TenantModel>
{
    public static GetCurrentTenantQuery Create() => new();
}
