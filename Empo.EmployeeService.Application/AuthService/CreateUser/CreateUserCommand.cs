using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.AuthService.CreateUser;

public class CreateUserCommand : CommandBase<Guid>
{
    public UserModel Request { get; set; } = new();

    public static CreateUserCommand Create(UserModel request)
    {
        return new CreateUserCommand
        {
            Request = request
        };
    }
}
