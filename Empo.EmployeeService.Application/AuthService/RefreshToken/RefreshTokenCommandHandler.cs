using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Application.AuthService.Login;
using Empo.EmployeeService.Application.Interface;

namespace Empo.EmployeeService.Application.AuthService.RefreshToken;

public class RefreshTokenCommandHandler : ICommandHandler<RefreshTokenCommand, LoginResponse>
{
    private readonly IUserService _service;
    private readonly IJwtService _jwtService;
    private readonly IPermissionService _permissionService;

    public RefreshTokenCommandHandler(
        IUserService service,
        IJwtService jwtService,
        IPermissionService permissionService)
    {
        _service = service;
        _jwtService = jwtService;
        _permissionService = permissionService;
    }

    public async Task<LoginResponse> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var token = command.Request?.RefreshToken;
        if (string.IsNullOrWhiteSpace(token))
            throw new BadRequestException("Refresh token is required.");

        var storedToken = await _service.GetRefreshTokenAsync(token);
        if (storedToken == null)
            throw new UnauthorizedAccessException("Invalid refresh token.");

        if (storedToken.ExpiresAt <= DateTime.UtcNow)
        {
            await _service.RemoveRefreshTokenAsync(storedToken.Id);
            await _service.SaveChangesAsync();
            throw new UnauthorizedAccessException("Refresh token has expired.");
        }

        var user = storedToken.User;
        if (user == null || !user.IsActive)
            throw new UnauthorizedAccessException("User account is inactive.");

        var permissions = await _permissionService.GetPermissionsForRoleAsync(user.RoleId);
        var accessToken = _jwtService.GenerateAccessToken(user, permissions);
        var accessTokenExpiry = _jwtService.GetAccessTokenExpiry();
        var newRefreshToken = _jwtService.GenerateRefreshToken();

        await _service.RemoveRefreshTokenAsync(storedToken.Id);
        await _service.AddRefreshTokwnAsync(new RefreshTokenModel
        {
            UserId = user.Id,
            Token = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });
        await _service.SaveChangesAsync();
        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            AccessTokenExpiresAt = accessTokenExpiry,
            UserId = user.Id,
            TenantId = user.TenantId != Guid.Empty ? user.TenantId : Constants.DefaultTenantId,
            CompanyName = !string.IsNullOrWhiteSpace(user.CompanyName) ? user.CompanyName : Constants.DefaultCompanyName,
            IsSetupCompleted = user.IsSetupCompleted,
            FullName = LoginResponse.ResolveFullName(user),
            Email = user.Email,
            EmployeeId = user.EmployeeId,
            Permissions = permissions,
            Role = user.Role?.Name ?? string.Empty
        };
    }
}
