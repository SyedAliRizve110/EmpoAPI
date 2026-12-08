using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.AuthService.UpdateUser;

public class UpdateUserStatusCommand : CommandBase<bool>
{
    public Guid UserId { get; }
    public bool IsActive { get; }

    private UpdateUserStatusCommand(Guid userId, bool isActive)
    {
        UserId = userId;
        IsActive = isActive;
    }

    public static UpdateUserStatusCommand Create(Guid userId, UpdateUserStatusRequest request) =>
        new(userId, request.IsActive);
}
