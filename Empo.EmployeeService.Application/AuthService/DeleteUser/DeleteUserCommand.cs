using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.AuthService.DeleteUser;

public class DeleteUserCommand : CommandBase<bool>
{
    public Guid UserId { get; set; }

    public static DeleteUserCommand Create(Guid userId) => new() { UserId = userId };
}
