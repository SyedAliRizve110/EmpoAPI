using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Application.Interface;

namespace Empo.EmployeeService.Application.AuthService.ChangePassword;

public class ChangePasswordCommandHandler : ICommandHandler<ChangePasswordCommand, bool>
{
    private readonly IUserService _service;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IUserContextService _userContext;

    public ChangePasswordCommandHandler(
        IUserService service,
        IPasswordHasherService passwordHasher,
        IUserContextService userContext)
    {
        _service = service;
        _passwordHasher = passwordHasher;
        _userContext = userContext;
    }

    public async Task<bool> Handle(ChangePasswordCommand command, CancellationToken cancellationToken)
    {
        var email = _userContext.GetEmail();
        if (string.IsNullOrWhiteSpace(email))
            throw new UnauthorizedAccessException("User identity not found in token.");

        var request = command.Request;
        if (request == null || string.IsNullOrWhiteSpace(request.CurrentPassword) || string.IsNullOrWhiteSpace(request.NewPassword))
            throw new BadRequestException("Current password and new password are required.");

        if (request.NewPassword.Length < 6)
            throw new BadRequestException("New password must be at least 6 characters long.");

        if (request.CurrentPassword == request.NewPassword)
            throw new BadRequestException("New password must be different from current password.");

        var user = await _service.GetByEmailAsync(email);
        if (user == null)
            throw new UnauthorizedAccessException("User not found.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("User account is inactive.");

        var isCurrentPasswordValid = await _passwordHasher.VerifyPassword(user, request.CurrentPassword, user.PasswordHash);
        if (!isCurrentPasswordValid)
            throw new BadRequestException("Current password is incorrect.");

        var hashedPassword = await _passwordHasher.HashPassword(email, request.NewPassword);
        await _service.UpdatePasswordAsync(email, hashedPassword);
        await _service.RevokeRefreshTokensAsync(user.Id);

        return true;
    }
}
