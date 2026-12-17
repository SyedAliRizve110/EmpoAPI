using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.PasswordGenerator;
using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Application.Employees.ServiceInterface;
using Empo.EmployeeService.Application.Interface;
using Empo.EmployeeService.Application.Notification;
using Empo.EmployeeService.Application.Notification.Models;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Empo.EmployeeService.Application.AuthService.CreateUser;

public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Guid>
{
    private readonly IUserService _userService;
    private readonly IRoleService _roleService;
    private readonly IEmployeeService _employeeService;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IMediator _mediator;
    private readonly ILogger<CreateUserCommandHandler> _logger;

    public CreateUserCommandHandler(
        IUserService userService,
        IRoleService roleService,
        IEmployeeService employeeService,
        IPasswordHasherService passwordHasher,
        IEmailTemplateService emailTemplateService,
        IMediator mediator,
        ILogger<CreateUserCommandHandler> logger)
    {
        _userService = userService;
        _roleService = roleService;
        _employeeService = employeeService;
        _passwordHasher = passwordHasher;
        _emailTemplateService = emailTemplateService;
        _mediator = mediator;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        if (request == null)
        {
            throw new BadRequestException("User details are required.");
        }

        if (request.EmployeeId == Guid.Empty)
        {
            throw new BadRequestException("EmployeeId is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new BadRequestException("Email is required.");
        }

        var employee = await _employeeService.GetEmployeeDetails(request.EmployeeId);
        if (employee == null)
        {
            throw new NotFoundException("Employee", request.EmployeeId);
        }

        if (await _userService.IsUserExistByEmployeeIdAsync(request.EmployeeId))
        {
            throw new AlreadyExistsException("User", "employeeId", request.EmployeeId);
        }

        if (await _userService.GetByEmailAsync(request.Email) != null)
        {
            throw new AlreadyExistsException("User", "email", request.Email);
        }

        if (!request.RoleId.HasValue || request.RoleId.Value == Guid.Empty)
        {
            throw new BadRequestException("RoleId is required.");
        }

        var roleId = request.RoleId.Value;
        var role = await _roleService.GetAsync(roleId);
        if (role == null)
        {
            throw new NotFoundException("Role", roleId);
        }
        if (!role.IsActive)
        {
            throw new BadRequestException("Selected role is inactive.");
        }

        var temporaryPassword = await RandomPasswordGenerator.RandomPassword();
        var passwordHash = _passwordHasher.HashPassword(temporaryPassword);

        var userModel = new UserModel
        {
            EmployeeId = request.EmployeeId,
            RoleId = roleId,
            UserName = string.IsNullOrWhiteSpace(request.UserName) ? request.Email : request.UserName,
            Email = request.Email,
            PasswordHash = passwordHash,
            PhoneNumber = request.PhoneNumber,
            EmailConfirmed = false,
            PhoneNumberConfirmed = false,
            IsActive = true
        };

        var userId = await _userService.CreateUserAsync(userModel);

        var displayName = $"{employee.FirstName} {employee.LastName}".Trim();
        if (string.IsNullOrWhiteSpace(displayName))
            displayName = userModel.UserName;

        await SendCredentialsNotificationAsync(userModel, displayName, temporaryPassword, cancellationToken);

        return userId;
    }

    private async Task SendCredentialsNotificationAsync(UserModel userModel, string displayName, string temporaryPassword,
        CancellationToken cancellationToken)
    {
        try
        {
            var emailBody = await _emailTemplateService.BuildWelcomeCredentialsEmailAsync(
                displayName,
                userModel.Email,
                temporaryPassword,
                cancellationToken);

            var notificationRequest = new SendNotificationRequest
            {
                SendEmail = true,
                SendSms = true,
                emailMessage = new EmailMessageModel
                {
                    To = userModel.Email,
                    Subject = "Welcome to JustFlow — Your Login Credentials",
                    Content = emailBody
                },
                smsMessage = new SmsMessageModel
                {
                    RecipientPhoneNumber = userModel.PhoneNumber ?? string.Empty,
                    Text = $"Welcome to JustFlow!\nEmail: {userModel.Email}\nPassword: {temporaryPassword}"
                }
            };

            await _mediator.Send(SendNotificationCommand.Create(notificationRequest), cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "User {Email} was created, but sending credentials notification failed.", userModel.Email);
        }
    }
}
