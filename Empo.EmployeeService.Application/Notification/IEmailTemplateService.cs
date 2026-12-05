namespace Empo.EmployeeService.Application.Notification;

public interface IEmailTemplateService
{
    Task<string> BuildWelcomeCredentialsEmailAsync(
        string userName,
        string email,
        string temporaryPassword,
        CancellationToken cancellationToken = default);
}
