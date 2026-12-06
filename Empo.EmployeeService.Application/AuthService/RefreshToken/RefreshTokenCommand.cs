using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.AuthService.Login;

namespace Empo.EmployeeService.Application.AuthService.RefreshToken;

public class RefreshTokenCommand : CommandBase<LoginResponse>
{
    public RefreshTokenRequest Request { get; set; } = null!;

    public static RefreshTokenCommand Create(RefreshTokenRequest request) => new() { Request = request };
}
