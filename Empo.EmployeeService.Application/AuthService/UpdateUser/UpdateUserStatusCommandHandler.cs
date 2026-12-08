using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.EmployeeService.Application.AuthService.Intrfaces;

namespace Empo.EmployeeService.Application.AuthService.UpdateUser;

public class UpdateUserStatusCommandHandler : ICommandHandler<UpdateUserStatusCommand, bool>
{
    private readonly IUserService _userService;

    public UpdateUserStatusCommandHandler(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<bool> Handle(UpdateUserStatusCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId == Guid.Empty)
            throw new BadRequestException("UserId is required.");

        if (!request.IsActive && request.UserId == Constants.AdminUserId)
            throw new ForbiddenException("The primary system administrator account cannot be deactivated.");

        var updated = await _userService.UpdateUserStatusAsync(request.UserId, request.IsActive);
        if (!updated)
            throw new NotFoundException("User", request.UserId);

        return true;
    }
}
