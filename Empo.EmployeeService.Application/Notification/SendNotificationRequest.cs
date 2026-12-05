using Empo.EmployeeService.Application.Notification.Models;

namespace Empo.EmployeeService.Application.Notification;

public class SendNotificationRequest
{
    public bool SendEmail { get; set; }
    public bool SendSms { get; set; }
    public EmailMessageModel emailMessage { get; set; } = new EmailMessageModel();
    public SmsMessageModel smsMessage { get; set; } = new SmsMessageModel();
}
