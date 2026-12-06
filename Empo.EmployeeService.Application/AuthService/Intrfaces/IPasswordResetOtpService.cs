namespace Empo.EmployeeService.Application.AuthService.Intrfaces;

public interface IPasswordResetOtpService
{
    Task SaveOtpAsync(Guid userId, string email, string otpHash, DateTime expiresAt);
    Task<PasswordResetOtpModel?> GetLatestActiveByEmailAsync(string email);
    Task IncrementAttemptAsync(Guid otpId, int maxAttempts);
    Task MarkAsUsedAsync(Guid otpId);
}

public record PasswordResetOtpModel(
    Guid Id,
    Guid UserId,
    string OtpHash,
    DateTime ExpiresAt,
    int AttemptCount,
    bool IsUsed);
