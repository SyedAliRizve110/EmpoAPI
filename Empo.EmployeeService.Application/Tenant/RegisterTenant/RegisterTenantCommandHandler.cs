using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.AuthService.ForgotPassword;
using Empo.EmployeeService.Application.AuthService.Login;
using Empo.EmployeeService.Application.Interface;
using Empo.EmployeeService.Application.Notification;
using Empo.EmployeeService.Application.Notification.Models;
using Empo.EmployeeService.Application.Tenant.Helpers;
using Empo.EmployeeService.Application.Tenant.Models;
using Empo.EmployeeService.Application.Tenant.ServiceInterface;

namespace Empo.EmployeeService.Application.Tenant.RegisterTenant;

public class RegisterTenantCommandHandler : ICommandHandler<RegisterTenantCommand, LoginResponse>
{
    private const int MaxOtpAttempts = 3;
    private const int RefreshTokenExpiryDays = 7;

    private readonly ITenantService _tenantService;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly INotificationService _notificationService;
    private readonly IEmailTemplateService _emailTemplateService;

    public RegisterTenantCommandHandler(
        ITenantService tenantService,
        IPasswordHasherService passwordHasher,
        IJwtService jwtService,
        INotificationService notificationService,
        IEmailTemplateService emailTemplateService)
    {
        _tenantService = tenantService;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _notificationService = notificationService;
        _emailTemplateService = emailTemplateService;
    }

    public async Task<LoginResponse> Handle(RegisterTenantCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var companyName = (request.CompanyName ?? string.Empty).Trim();
        var firstName = (request.AdminFirstName ?? string.Empty).Trim();
        var lastName = (request.AdminLastName ?? string.Empty).Trim();
        var normalizedEmail = (request.Email ?? string.Empty).Trim().ToLowerInvariant();
        var otp = (request.Otp ?? string.Empty).Trim();

        ValidateRequest(companyName, firstName, normalizedEmail, request.Password, otp);

        var slug = TenantRegistrationHelper.NormalizeAndValidateSlug(request.Slug, companyName);
        var otpId = await VerifyOtpAsync(normalizedEmail, otp, cancellationToken);

        await TenantRegistrationHelper.EnsureSlugAndEmailAvailableAsync(
            _tenantService, slug, normalizedEmail, request.Email!, cancellationToken);

        var passwordHash = await _passwordHasher.HashPassword(normalizedEmail, request.Password);
        var refreshToken = _jwtService.GenerateRefreshToken();

        var created = await _tenantService.CreateTenantWorkspaceAsync(new CreateTenantWorkspaceModel
        {
            OtpId = otpId,
            CompanyName = companyName,
            Slug = slug,
            Industry = string.IsNullOrWhiteSpace(request.Industry) ? null : request.Industry.Trim(),
            TimeZoneId = string.IsNullOrWhiteSpace(request.TimeZoneId) ? "UTC" : request.TimeZoneId.Trim(),
            AdminFirstName = firstName,
            AdminLastName = lastName,
            Email = normalizedEmail,
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            PasswordHash = passwordHash,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(RefreshTokenExpiryDays)
        }, cancellationToken);

        var accessToken = _jwtService.GenerateAccessToken(created.User, created.Permissions);
        var accessTokenExpiry = _jwtService.GetAccessTokenExpiry();

        await TrySendWelcomeEmailAsync(normalizedEmail, firstName, companyName, cancellationToken);

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAt = accessTokenExpiry,
            UserId = created.User.Id,
            TenantId = created.User.TenantId,
            CompanyName = created.User.CompanyName ?? companyName,
            IsSetupCompleted = created.User.IsSetupCompleted,
            EmployeeId = created.User.EmployeeId,
            FullName = LoginResponse.ResolveFullName(created.User),
            Email = created.User.Email,
            Role = created.User.Role?.Name ?? "Admin",
            Permissions = created.Permissions
        };
    }

    private static void ValidateRequest(
        string companyName,
        string firstName,
        string normalizedEmail,
        string? password,
        string otp)
    {
        if (string.IsNullOrWhiteSpace(companyName))
            throw new BadRequestException("Company name is required.");
        if (string.IsNullOrWhiteSpace(firstName))
            throw new BadRequestException("Admin first name is required.");
        if (string.IsNullOrWhiteSpace(normalizedEmail))
            throw new BadRequestException("Email is required.");
        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            throw new BadRequestException("Password must be at least 6 characters.");
        if (string.IsNullOrWhiteSpace(otp))
            throw new BadRequestException("Email verification OTP is required.");
    }

    private async Task<Guid> VerifyOtpAsync(string normalizedEmail, string otp, CancellationToken cancellationToken)
    {
        var otpRecord = await _tenantService.GetLatestActiveOtpByEmailAsync(normalizedEmail, cancellationToken);
        if (otpRecord == null || otpRecord.ExpiresAt <= DateTime.UtcNow || otpRecord.AttemptCount >= MaxOtpAttempts)
            throw new BadRequestException("Invalid or expired verification code. Please request a new OTP.");

        var submittedHash = OtpHelper.HashOtp(otp);
        if (string.Equals(submittedHash, otpRecord.OtpHash, StringComparison.OrdinalIgnoreCase))
            return otpRecord.Id;

        await _tenantService.IncrementOtpAttemptAsync(otpRecord.Id, MaxOtpAttempts, cancellationToken);
        if (otpRecord.AttemptCount + 1 >= MaxOtpAttempts)
            throw new BadRequestException("Too many invalid attempts. Please request a new OTP.");

        throw new BadRequestException("Invalid verification code.");
    }

    private async Task TrySendWelcomeEmailAsync(
        string email,
        string firstName,
        string companyName,
        CancellationToken cancellationToken)
    {
        try
        {
            var emailBody = await _emailTemplateService.BuildTenantWorkspaceWelcomeEmailAsync(
                firstName,
                companyName,
                email,
                cancellationToken);

            await _notificationService.SendEmailAsync(new EmailMessageModel
            {
                To = email,
                Subject = $"Welcome to {companyName} on JustFlow",
                Content = emailBody
            }, cancellationToken);
        }
        catch
        {
            // Best-effort welcome email
        }
    }
}
