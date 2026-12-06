using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;

namespace Empo.EmployeeService.Application.Common;

public static class OwnershipGuard
{
    public static void EnsureSelf(IUserContextService userContext, Guid targetEmployeeId)
    {
        var currentEmployeeId = userContext.GetEmployeeId();
        if (!currentEmployeeId.HasValue || currentEmployeeId.Value != targetEmployeeId)
            throw new ForbiddenException("You can only perform this action for your own employee record.");
    }

    public static void EnsureSelfOrPermission(IUserContextService userContext, Guid targetEmployeeId, string manageAnyPermission)
    {
        if (userContext.HasPermission(manageAnyPermission))
            return;

        var currentEmployeeId = userContext.GetEmployeeId();
        if (!currentEmployeeId.HasValue || currentEmployeeId.Value != targetEmployeeId)
            throw new ForbiddenException("You do not have permission to access another employee's record.");
    }
}
