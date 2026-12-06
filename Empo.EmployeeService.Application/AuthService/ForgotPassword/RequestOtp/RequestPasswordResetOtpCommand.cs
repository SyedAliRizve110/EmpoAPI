using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.AuthService.ForgotPassword.RequestOtp;

public class RequestPasswordResetOtpCommand : CommandBase<bool>
{
    public RequestPasswordResetOtpRequest Request { get; set; } = null!;

    public static RequestPasswordResetOtpCommand Create(RequestPasswordResetOtpRequest request) =>
        new() { Request = request };
}
