using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.AuthService.Login;

namespace Empo.EmployeeService.Application.Tenant.RegisterTenant;

public class RegisterTenantCommand : CommandBase<LoginResponse>
{
    public RegisterTenantRequest Request { get; }

    private RegisterTenantCommand(RegisterTenantRequest request)
    {
        Request = request;
    }

    public static RegisterTenantCommand Create(RegisterTenantRequest request) => new(request);
}
