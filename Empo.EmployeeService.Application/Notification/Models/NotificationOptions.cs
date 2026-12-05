namespace Empo.EmployeeService.Application.Notification.Models;

public sealed class NotificationOptions
{
    public const string SectionName = "Notifications";
    public BrevoSettings Brevo { get; init; } = new();
    public TelegramSettings Telegram { get; init; } = new();
}
