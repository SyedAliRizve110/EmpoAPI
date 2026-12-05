using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;

namespace Empo.EmployeeService.Application.Notification;

public class SendNotificationCommandHandler(INotificationService notificationService)
    : ICommandHandler<SendNotificationCommand, bool>
{
    public async Task<bool> Handle(SendNotificationCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        if (!request.SendEmail && !request.SendSms)
            throw new BadRequestException("At least one notification channel (Email or SMS) must be enabled.");

        if (request.SendEmail && request.SendSms)
        {
            await notificationService.SendBothAsync(request.emailMessage, request.smsMessage, cancellationToken);
        }
        else if (request.SendEmail)
        {
            await notificationService.SendEmailAsync(request.emailMessage, cancellationToken);
        }
        else
        {
            await notificationService.SendSmsAsync(request.smsMessage, cancellationToken);
        }

        return true;
    }
}
