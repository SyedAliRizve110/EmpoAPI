using Empo.EmployeeService.Application.Notification;
using System.Net;

namespace Empo.EmployeeService.Infrastructure.Data.EmailTemplate;

public sealed class EmailTemplateService : IEmailTemplateService
{
    private static readonly string TemplatePath = Path.Combine(
        AppContext.BaseDirectory,
        "Data",
        "EmailTemplate",
        "WelcomeUserEmail.html");

    public async Task<string> BuildWelcomeCredentialsEmailAsync(
        string userName,
        string email,
        string temporaryPassword,
        CancellationToken cancellationToken = default)
    {
        var template = await File.ReadAllTextAsync(TemplatePath, cancellationToken);

        return template
            .Replace("{{UserName}}", WebUtility.HtmlEncode(userName), StringComparison.Ordinal)
            .Replace("{{Email}}", WebUtility.HtmlEncode(email), StringComparison.Ordinal)
            .Replace("{{TemporaryPassword}}", WebUtility.HtmlEncode(temporaryPassword), StringComparison.Ordinal)
            .Replace("{{Year}}", DateTime.UtcNow.Year.ToString(), StringComparison.Ordinal);
    }
}
