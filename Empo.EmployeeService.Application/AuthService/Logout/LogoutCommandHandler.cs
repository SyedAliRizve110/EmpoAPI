using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.AuthService.Intrfaces;

namespace Empo.EmployeeService.Application.AuthService.Logout;

public class LogoutCommandHandler : ICommandHandler<LogoutCommand, bool>
{
    private readonly IUserService _service;
    private readonly IUserContextService _userContext;

    public LogoutCommandHandler(IUserService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<bool> Handle(LogoutCommand command, CancellationToken cancellationToken)
    {
        var userId = _userContext.GetUserId()
            ?? throw new UnauthorizedAccessException("User identity not found in token.");

        await _service.RevokeRefreshTokensAsync(userId, command.Request?.RefreshToken);
        return true;
    }
}
