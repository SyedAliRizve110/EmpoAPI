using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.AuthService.ChangePassword;

public class ChangePasswordCommand : CommandBase<bool>
{
    public ChangePasswordRequest Request { get; set; } = null!;

    public static ChangePasswordCommand Create(ChangePasswordRequest request) => new() { Request = request };
}
