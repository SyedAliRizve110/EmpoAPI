using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Application.Interface;

namespace Empo.EmployeeService.Application.AuthService.ForgotPassword;

public class ForgotPasswordCommandHandler : ICommandHandler<ForgotPasswordCommand, bool>
{
    private const int MaxAttempts = 3;

    private readonly IUserService _service;
    private readonly IPasswordResetOtpService _otpService;
    private readonly IPasswordHasherService _passwordHasher;

    public ForgotPasswordCommandHandler(
        IUserService service,
        IPasswordResetOtpService otpService,
        IPasswordHasherService passwordHasher)
    {
        _service = service;
        _otpService = otpService;
        _passwordHasher = passwordHasher;
    }

    public async Task<bool> Handle(ForgotPasswordCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        var email = request?.Email?.Trim();
        var otp = request?.Otp?.Trim();
        var newPassword = request?.NewPassword;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(otp) || string.IsNullOrWhiteSpace(newPassword))
            throw new BadRequestException("Email, OTP, and new password are required.");

        if (newPassword.Length < 8)
            throw new BadRequestException("New password must be at least 8 characters long.");

        var otpRecord = await _otpService.GetLatestActiveByEmailAsync(email);
        if (otpRecord == null || otpRecord.IsUsed || otpRecord.ExpiresAt <= DateTime.UtcNow || otpRecord.AttemptCount >= MaxAttempts)
            throw new BadRequestException("Invalid or expired OTP.");

        var submittedHash = OtpHelper.HashOtp(otp);
        if (!string.Equals(submittedHash, otpRecord.OtpHash, StringComparison.OrdinalIgnoreCase))
        {
            await _otpService.IncrementAttemptAsync(otpRecord.Id, MaxAttempts);
            if (otpRecord.AttemptCount + 1 >= MaxAttempts)
                throw new BadRequestException("Too many invalid attempts. Please request a new OTP.");

            throw new BadRequestException("Invalid OTP.");
        }

        var user = await _service.GetByEmailAsync(email);
        if (user == null || !user.IsActive)
            throw new BadRequestException("Invalid or expired OTP.");

        await _otpService.MarkAsUsedAsync(otpRecord.Id);

        var hashedPassword = await _passwordHasher.HashPassword(user.Email, newPassword);
        var isPassUpdated = await _service.UpdatePasswordAsync(user.Email, hashedPassword);
        await _service.RevokeRefreshTokensAsync(user.Id);

        return isPassUpdated;
    }
}
