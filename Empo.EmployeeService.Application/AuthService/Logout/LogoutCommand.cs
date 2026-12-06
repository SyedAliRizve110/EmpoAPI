using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.AuthService.Logout;

public class LogoutCommand : CommandBase<bool>
{
    public LogoutRequest? Request { get; set; }

    public static LogoutCommand Create(LogoutRequest? request = null) => new() { Request = request };
}
