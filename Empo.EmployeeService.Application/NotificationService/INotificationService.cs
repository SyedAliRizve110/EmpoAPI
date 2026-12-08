using Empo.EmployeeService.Application.Notification.Models;

namespace Empo.EmployeeService.Application.Notification;

public interface INotificationService
{
    Task SendEmailAsync(EmailMessageModel email, CancellationToken cancellationToken = default);
    Task SendSmsAsync(SmsMessageModel sms, CancellationToken cancellationToken = default);
    Task SendBothAsync(EmailMessageModel email, SmsMessageModel sms, CancellationToken cancellationToken = default);
}
