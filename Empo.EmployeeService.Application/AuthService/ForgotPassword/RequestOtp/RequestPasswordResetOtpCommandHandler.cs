using System.Security.Cryptography;
using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Application.Notification;
using Empo.EmployeeService.Application.Notification.Models;
using MediatR;

namespace Empo.EmployeeService.Application.AuthService.ForgotPassword.RequestOtp;

public class RequestPasswordResetOtpCommandHandler : ICommandHandler<RequestPasswordResetOtpCommand, bool>
{
    private const int OtpExpiryMinutes = 10;

    private readonly IUserService _userService;
    private readonly IPasswordResetOtpService _otpService;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IMediator _mediator;

    public RequestPasswordResetOtpCommandHandler(
        IUserService userService,
        IPasswordResetOtpService otpService,
        IEmailTemplateService emailTemplateService,
        IMediator mediator)
    {
        _userService = userService;
        _otpService = otpService;
        _emailTemplateService = emailTemplateService;
        _mediator = mediator;
    }

    public async Task<bool> Handle(RequestPasswordResetOtpCommand command, CancellationToken cancellationToken)
    {
        var email = command.Request?.Email?.Trim();
        if (string.IsNullOrWhiteSpace(email))
            throw new BadRequestException("Email is required.");

        var user = await _userService.GetByEmailAsync(email);
        if (user == null || !user.IsActive)
            return true;

        var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        var otpHash = OtpHelper.HashOtp(otp);

        await _otpService.SaveOtpAsync(
            user.Id,
            user.Email,
            otpHash,
            DateTime.UtcNow.AddMinutes(OtpExpiryMinutes));

        var displayName = $"{user.Employee?.FirstName} {user.Employee?.LastName}".Trim();
        if (string.IsNullOrWhiteSpace(displayName))
            displayName = user.UserName;

        var emailBody = await _emailTemplateService.BuildPasswordResetOtpEmailAsync(
            displayName,
            otp,
            OtpExpiryMinutes,
            cancellationToken);

        await _mediator.Send(SendNotificationCommand.Create(new SendNotificationRequest
        {
            SendEmail = true,
            emailMessage = new EmailMessageModel
            {
                To = user.Email,
                Subject = "JustFlow — Password Reset OTP",
                Content = emailBody
            }
        }), cancellationToken);

        return true;
    }
}
