namespace Empo.EmployeeService.Application.Tenant.Models;

public record EmailVerificationOtpModel(
    Guid Id,
    string Email,
    string OtpHash,
    DateTime ExpiresAt,
    int AttemptCount,
    bool IsUsed,
    DateTime DateCreated);
