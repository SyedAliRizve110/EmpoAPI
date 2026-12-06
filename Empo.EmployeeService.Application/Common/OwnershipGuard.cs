using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Leaves.LeaveRequest;

namespace Empo.EmployeeService.Application.Common;

public static class OwnershipGuard
{
    public static void EnsureSelf(IUserContextService userContext, Guid targetEmployeeId)
    {
        var currentEmployeeId = userContext.GetEmployeeId();
        if (!currentEmployeeId.HasValue || currentEmployeeId.Value != targetEmployeeId)
            throw new ForbiddenException("You can only perform this action for your own employee record.");
    }

    public static void EnsureSelfOrPermission(
        IUserContextService userContext,
        Guid targetEmployeeId,
        string manageAnyPermission)
    {
        if (userContext.HasPermission(manageAnyPermission))
            return;

        var currentEmployeeId = userContext.GetEmployeeId();
        if (!currentEmployeeId.HasValue || currentEmployeeId.Value != targetEmployeeId)
            throw new ForbiddenException("You do not have permission to access another employee's record.");
    }

    public static void EnsureCanApproveOrReject(
        IUserContextService userContext,
        LeaveApprovalDetails? details,
        Guid leaveId)
    {
        if (details == null || !details.IsPending)
            throw new BadRequestException($"Leave request with ID {leaveId} does not exist or is not pending.");

        var currentEmployeeId = userContext.GetEmployeeId();
        if (currentEmployeeId.HasValue && details.EmployeeId == currentEmployeeId.Value)
            throw new ForbiddenException("You cannot approve or reject your own leave request.");

        if (userContext.HasPermission(EmployeePermissions.LeaveRequestManageAny))
            return;

        var isManager = currentEmployeeId.HasValue &&
            (details.DepartmentManagerId == currentEmployeeId.Value ||
             details.BranchManagerId == currentEmployeeId.Value);

        if (!isManager)
            throw new ForbiddenException("You can only approve or reject leave requests for employees in your department or branch.");
    }
}
