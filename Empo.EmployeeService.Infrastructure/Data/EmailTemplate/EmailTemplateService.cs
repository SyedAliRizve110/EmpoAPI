using Empo.EmployeeService.Application.Notification;
using System.Net;

namespace Empo.EmployeeService.Infrastructure.Data.EmailTemplate;

public sealed class EmailTemplateService : IEmailTemplateService
{
    private static readonly string WelcomeTemplatePath = Path.Combine(
        AppContext.BaseDirectory,
        "Data",
        "EmailTemplate",
        "WelcomeUserEmail.html");

    private static readonly string OtpTemplatePath = Path.Combine(
        AppContext.BaseDirectory,
        "Data",
        "EmailTemplate",
        "PasswordResetOtpEmail.html");

    private static readonly string TenantRegistrationOtpTemplatePath = Path.Combine(
        AppContext.BaseDirectory,
        "Data",
        "EmailTemplate",
        "TenantRegistrationOtpEmail.html");

    private static readonly string TenantWorkspaceWelcomeTemplatePath = Path.Combine(
        AppContext.BaseDirectory,
        "Data",
        "EmailTemplate",
        "TenantWorkspaceWelcomeEmail.html");

    public async Task<string> BuildWelcomeCredentialsEmailAsync(
        string userName,
        string email,
        string temporaryPassword,
        CancellationToken cancellationToken = default)
    {
        var template = await File.ReadAllTextAsync(WelcomeTemplatePath, cancellationToken);

        return template
            .Replace("{{UserName}}", WebUtility.HtmlEncode(userName), StringComparison.Ordinal)
            .Replace("{{Email}}", WebUtility.HtmlEncode(email), StringComparison.Ordinal)
            .Replace("{{TemporaryPassword}}", WebUtility.HtmlEncode(temporaryPassword), StringComparison.Ordinal)
            .Replace("{{Year}}", DateTime.UtcNow.Year.ToString(), StringComparison.Ordinal);
    }

    public async Task<string> BuildPasswordResetOtpEmailAsync(
        string userName,
        string otp,
        int expiryMinutes,
        CancellationToken cancellationToken = default)
    {
        var template = await File.ReadAllTextAsync(OtpTemplatePath, cancellationToken);

        return template
            .Replace("{{UserName}}", WebUtility.HtmlEncode(userName), StringComparison.Ordinal)
            .Replace("{{Otp}}", WebUtility.HtmlEncode(otp), StringComparison.Ordinal)
            .Replace("{{ExpiryMinutes}}", expiryMinutes.ToString(), StringComparison.Ordinal)
            .Replace("{{Year}}", DateTime.UtcNow.Year.ToString(), StringComparison.Ordinal);
    }

    public async Task<string> BuildTenantRegistrationOtpEmailAsync(
        string userName,
        string companyName,
        string otp,
        int expiryMinutes,
        CancellationToken cancellationToken = default)
    {
        var template = await File.ReadAllTextAsync(TenantRegistrationOtpTemplatePath, cancellationToken);

        return template
            .Replace("{{UserName}}", WebUtility.HtmlEncode(userName), StringComparison.Ordinal)
            .Replace("{{CompanyName}}", WebUtility.HtmlEncode(companyName), StringComparison.Ordinal)
            .Replace("{{Otp}}", WebUtility.HtmlEncode(otp), StringComparison.Ordinal)
            .Replace("{{ExpiryMinutes}}", expiryMinutes.ToString(), StringComparison.Ordinal)
            .Replace("{{Year}}", DateTime.UtcNow.Year.ToString(), StringComparison.Ordinal);
    }

    public async Task<string> BuildTenantWorkspaceWelcomeEmailAsync(
        string userName,
        string companyName,
        string email,
        CancellationToken cancellationToken = default)
    {
        var template = await File.ReadAllTextAsync(TenantWorkspaceWelcomeTemplatePath, cancellationToken);

        return template
            .Replace("{{UserName}}", WebUtility.HtmlEncode(userName), StringComparison.Ordinal)
            .Replace("{{CompanyName}}", WebUtility.HtmlEncode(companyName), StringComparison.Ordinal)
            .Replace("{{Email}}", WebUtility.HtmlEncode(email), StringComparison.Ordinal)
            .Replace("{{Year}}", DateTime.UtcNow.Year.ToString(), StringComparison.Ordinal);
    }
}
