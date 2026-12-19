using Empo.EmployeeService.Application.Notification;
using Empo.EmployeeService.Application.Notification.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net.Http.Json;

namespace Empo.EmployeeService.Infrastructure.Data.Services;

public sealed class NotificationService(
    HttpClient httpClient,
    IOptions<NotificationOptions> options,
    ILogger<NotificationService> logger) : INotificationService
{
    private readonly NotificationOptions _settings = options.Value;

    public async Task SendBothAsync(EmailMessageModel email, SmsMessageModel sms, CancellationToken cancellationToken = default)
    {
        await Task.WhenAll(
            SendEmailAsync(email, cancellationToken),
            SendSmsAsync(sms, cancellationToken)
        );
    }

    public async Task SendEmailAsync(EmailMessageModel email, CancellationToken cancellationToken = default)
    {
        var brevo = _settings.Brevo;
        if (string.IsNullOrWhiteSpace(brevo.FromEmail))
            throw new InvalidOperationException("Brevo FromEmail setting is not configured.");

        if (!string.IsNullOrWhiteSpace(brevo.ApiKey))
        {
            await SendEmailViaBrevoApiAsync(brevo, email, cancellationToken);
            return;
        }

        if (string.IsNullOrWhiteSpace(brevo.SmtpHost) ||
            string.IsNullOrWhiteSpace(brevo.SmtpUser) ||
            string.IsNullOrWhiteSpace(brevo.SmtpKey))
            throw new InvalidOperationException("Brevo API key or SMTP settings are not configured.");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(brevo.FromName, brevo.FromEmail));

        foreach (var address in SplitAddresses(email.To))
        {
            message.To.Add(MailboxAddress.Parse(address));
        }

        if (!string.IsNullOrWhiteSpace(email.CC))
        {
            foreach (var cc in SplitAddresses(email.CC))
            {
                message.Cc.Add(MailboxAddress.Parse(cc));
            }
        }

        message.Subject = email.Subject;
        message.Body = new BodyBuilder
        {
            HtmlBody = email.Content
        }.ToMessageBody();

        var socketOptions = brevo.SmtpPort == 465
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;

        try
        {
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(brevo.SmtpHost, brevo.SmtpPort, socketOptions, cancellationToken);
            await smtp.AuthenticateAsync(brevo.SmtpUser, brevo.SmtpKey, cancellationToken);
            await smtp.SendAsync(message, cancellationToken);
            await smtp.DisconnectAsync(true, cancellationToken);

            logger.LogInformation("Email notification sent to {Recipients} with subject {Subject}", email.To, email.Subject);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email notification to {Recipients} via {SmtpHost}:{SmtpPort}", email.To, brevo.SmtpHost, brevo.SmtpPort);
            throw;
        }
    }

    private async Task SendEmailViaBrevoApiAsync(BrevoSettings brevo, EmailMessageModel email, CancellationToken cancellationToken)
    {
        var toList = SplitAddresses(email.To).Select(address => new { email = address }).ToArray();
        var ccList = string.IsNullOrWhiteSpace(email.CC)
            ? null
            : SplitAddresses(email.CC).Select(address => new { email = address }).ToArray();

        var payload = new Dictionary<string, object?>
        {
            ["sender"] = new { name = brevo.FromName, email = brevo.FromEmail },
            ["to"] = toList,
            ["subject"] = email.Subject,
            ["htmlContent"] = email.Content
        };

        if (ccList is { Length: > 0 })
            payload["cc"] = ccList;

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.brevo.com/v3/smtp/email")
        {
            Content = JsonContent.Create(payload)
        };
        request.Headers.Add("api-key", brevo.ApiKey);

        try
        {
            using var response = await httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
                logger.LogError("Brevo API email failed with status {StatusCode}: {Body}", response.StatusCode, errorBody);
                throw new HttpRequestException($"Brevo API returned {(int)response.StatusCode}: {errorBody}");
            }

            logger.LogInformation("Email notification sent via Brevo API to {Recipients} with subject {Subject}", email.To, email.Subject);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email notification to {Recipients} via Brevo HTTP API", email.To);
            throw;
        }
    }

    public async Task SendSmsAsync(SmsMessageModel sms, CancellationToken cancellationToken = default)
    {
        var telegram = _settings.Telegram;
        if (string.IsNullOrWhiteSpace(telegram.BotToken) || string.IsNullOrWhiteSpace(telegram.ChatId))
            throw new InvalidOperationException("Telegram settings (BotToken, ChatId) are not configured.");

        var url = $"https://api.telegram.org/bot{telegram.BotToken}/sendMessage";
        var text = string.IsNullOrWhiteSpace(sms.RecipientPhoneNumber)
            ? sms.Text
            : $"[{sms.RecipientPhoneNumber}] {sms.Text}";

        var payload = new
        {
            chat_id = telegram.ChatId,
            text
        };

        try
        {
            using var response = await httpClient.PostAsJsonAsync(url, payload, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
                logger.LogError("Telegram notification failed with status {StatusCode}: {Body}", response.StatusCode, errorBody);
                throw new HttpRequestException($"Telegram API returned {(int)response.StatusCode}: {errorBody}");
            }

            logger.LogInformation("Telegram notification sent to chat {ChatId}", telegram.ChatId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send Telegram notification to chat {ChatId}", telegram.ChatId);
            throw;
        }
    }

    private static IEnumerable<string> SplitAddresses(string addresses) =>
        addresses.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
