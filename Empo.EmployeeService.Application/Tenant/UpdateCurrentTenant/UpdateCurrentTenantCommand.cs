using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Tenant.Models;

namespace Empo.EmployeeService.Application.Tenant.UpdateCurrentTenant;

public class UpdateCurrentTenantCommand : CommandBase<TenantModel>
{
    public UpdateTenantRequest Request { get; }

    private UpdateCurrentTenantCommand(UpdateTenantRequest request)
    {
        Request = request;
    }

    public static UpdateCurrentTenantCommand Create(UpdateTenantRequest request) => new(request);
}
