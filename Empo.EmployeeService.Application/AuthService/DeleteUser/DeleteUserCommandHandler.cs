using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.EmployeeService.Application.AuthService.Intrfaces;

namespace Empo.EmployeeService.Application.AuthService.DeleteUser;

public class DeleteUserCommandHandler(IUserService userService)
    : ICommandHandler<DeleteUserCommand, bool>
{
    public async Task<bool> Handle(DeleteUserCommand command, CancellationToken cancellationToken)
    {
        if (command.UserId == Guid.Empty)
            throw new BadRequestException("UserId is required.");

        var user = await userService.GetByIdAsync(command.UserId);
        if (user == null)
            throw new NotFoundException("User", command.UserId);

        if (user.Id == Constants.AdminUserId ||
            user.RoleId == Constants.AdminRoleId ||
            string.Equals(user.Role?.Name, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            throw new ForbiddenException("Admin user cannot be deleted.");
        }

        return await userService.DeleteUserAsync(command.UserId);
    }
}
