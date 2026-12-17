using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Tenant.RequestRegistrationOtp;

public class RequestTenantRegistrationOtpCommand : CommandBase<bool>
{
    public RequestTenantRegistrationOtpRequest Request { get; }

    private RequestTenantRegistrationOtpCommand(RequestTenantRegistrationOtpRequest request)
    {
        Request = request;
    }

    public static RequestTenantRegistrationOtpCommand Create(RequestTenantRegistrationOtpRequest request) => new(request);
}
