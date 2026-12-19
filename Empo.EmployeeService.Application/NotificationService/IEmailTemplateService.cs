namespace Empo.EmployeeService.Application.Notification;

public interface IEmailTemplateService
{
    Task<string> BuildWelcomeCredentialsEmailAsync(
        string userName,
        string email,
        string temporaryPassword,
        CancellationToken cancellationToken = default);

    Task<string> BuildPasswordResetOtpEmailAsync(
        string userName,
        string otp,
        int expiryMinutes,
        CancellationToken cancellationToken = default);

    Task<string> BuildTenantRegistrationOtpEmailAsync(
        string userName,
        string companyName,
        string otp,
        int expiryMinutes,
        CancellationToken cancellationToken = default);

    Task<string> BuildTenantWorkspaceWelcomeEmailAsync(
        string userName,
        string companyName,
        string email,
        CancellationToken cancellationToken = default);
}
