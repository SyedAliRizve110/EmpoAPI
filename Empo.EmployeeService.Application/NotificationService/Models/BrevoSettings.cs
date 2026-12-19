namespace Empo.EmployeeService.Application.Notification.Models;

public sealed class BrevoSettings
{
    public string ApiKey { get; init; } = string.Empty;
    public string SmtpHost { get; init; } = "smtp-relay.brevo.com";
    public int SmtpPort { get; init; } = 587;
    public string SmtpUser { get; init; } = string.Empty;
    public string SmtpKey { get; init; } = string.Empty;
    public string FromName { get; init; } = "Justflow";
    public string FromEmail { get; init; } = string.Empty;
}
