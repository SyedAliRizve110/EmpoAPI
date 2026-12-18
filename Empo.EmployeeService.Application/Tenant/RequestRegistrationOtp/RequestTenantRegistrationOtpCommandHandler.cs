using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.AuthService.ForgotPassword;
using Empo.EmployeeService.Application.Notification;
using Empo.EmployeeService.Application.Notification.Models;
using Empo.EmployeeService.Application.Tenant.Helpers;
using Empo.EmployeeService.Application.Tenant.ServiceInterface;
using System.Security.Cryptography;

namespace Empo.EmployeeService.Application.Tenant.RequestRegistrationOtp;

public class RequestTenantRegistrationOtpCommandHandler : ICommandHandler<RequestTenantRegistrationOtpCommand, bool>
{
    private const int OtpExpiryMinutes = 10;
    private const int ResendCooldownSeconds = 60;

    private readonly ITenantService _tenantService;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly INotificationService _notificationService;

    public RequestTenantRegistrationOtpCommandHandler(
        ITenantService tenantService,
        IEmailTemplateService emailTemplateService,
        INotificationService notificationService)
    {
        _tenantService = tenantService;
        _emailTemplateService = emailTemplateService;
        _notificationService = notificationService;
    }

    public async Task<bool> Handle(RequestTenantRegistrationOtpCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var companyName = (request.CompanyName ?? string.Empty).Trim();
        var firstName = (request.AdminFirstName ?? string.Empty).Trim();
        var normalizedEmail = (request.Email ?? string.Empty).Trim().ToLowerInvariant();

        //check excepttions for company name, first name and email
        CheckExceptions(companyName, firstName, normalizedEmail);

        //Validate and normalize the slug, and check availability of slug and email
        var slug = TenantRegistrationHelper.NormalizeAndValidateSlug(request.Slug, companyName);
        await TenantRegistrationHelper.EnsureSlugAndEmailAvailableAsync(
            _tenantService, slug, normalizedEmail, request.Email!, cancellationToken);

        // Check if an OTP has been sent recently
        var latestActiveOtp = await _tenantService.GetLatestActiveOtpByEmailAsync(normalizedEmail, cancellationToken);
        if (latestActiveOtp != null)
        {
            var elapsedSeconds = (DateTime.UtcNow - latestActiveOtp.DateCreated).TotalSeconds;
            if (elapsedSeconds < ResendCooldownSeconds)
            {
                var remainingSeconds = Math.Max(1, (int)Math.Ceiling(ResendCooldownSeconds - elapsedSeconds));
                throw new BadRequestException($"Please wait {remainingSeconds} seconds before requesting another verification code.");
            }
        }

        // Generate a new OTP, hash it, and make email template

        var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        var otpHash = OtpHelper.HashOtp(otp);
        var emailBody = await _emailTemplateService.BuildTenantRegistrationOtpEmailAsync(
            firstName,
            companyName,
            otp,
            OtpExpiryMinutes,
            cancellationToken);

        // send otp email and save the otp hash with expiry time
        await _notificationService.SendEmailAsync(new EmailMessageModel
        {
            To = normalizedEmail,
            Subject = "JustFlow — Workspace Verification Code",
            Content = emailBody
        }, cancellationToken);

        await _tenantService.SaveRegistrationOtpAsync(
            normalizedEmail,
            otpHash,
            DateTime.UtcNow.AddMinutes(OtpExpiryMinutes),
            cancellationToken);

        return true;
    }
    private static void CheckExceptions(string companyName, string firstName, string normalizedEmail)
    {
        if (string.IsNullOrWhiteSpace(companyName))
            throw new BadRequestException("Company name is required.");
        if (string.IsNullOrWhiteSpace(firstName))
            throw new BadRequestException("Admin first name is required.");
        if (string.IsNullOrWhiteSpace(normalizedEmail))
            throw new BadRequestException("Email is required.");
    }
}
