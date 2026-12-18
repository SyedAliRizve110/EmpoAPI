using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Attendence.Regularization.Models;
using Empo.EmployeeService.Application.Enums;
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

        EnsureCanManageReporteeApproval(
            userContext,
            details.EmployeeId,
            details.DepartmentManagerId,
            details.BranchManagerId,
            EmployeePermissions.LeaveManage,
            "leave request");
    }

    public static void EnsureCanManageReporteeApproval(
        IUserContextService userContext,
        Guid targetEmployeeId,
        Guid? departmentManagerId,
        Guid? branchManagerId,
        string manageAllPermission,
        string resourceLabel,
        string? secondaryManageAllPermission = null)
    {
        var currentEmployeeId = userContext.GetEmployeeId();
        if (currentEmployeeId.HasValue && targetEmployeeId == currentEmployeeId.Value)
            throw new ForbiddenException($"You cannot approve or reject your own {resourceLabel}.");

        if (userContext.HasPermission(manageAllPermission)
            || (!string.IsNullOrEmpty(secondaryManageAllPermission) && userContext.HasPermission(secondaryManageAllPermission)))
            return;

        var isManager = currentEmployeeId.HasValue &&
            (departmentManagerId == currentEmployeeId.Value ||
             branchManagerId == currentEmployeeId.Value);

        if (!isManager)
            throw new ForbiddenException($"You can only approve or reject {resourceLabel}s for employees in your department or branch.");
    }

    public static Guid EnsureCanReviewRegularization(
        IUserContextService userContext,
        RegularizationApprovalDetails? details,
        Guid requestId)
    {
        if (details == null)
            throw new NotFoundException("AttendanceRegularization", requestId);

        if (details.Status != RegularizationRequestStatus.Pending)
            throw new BadRequestException($"Regularization request with ID {requestId} is already {details.Status}.");

        EnsureCanManageReporteeApproval(
            userContext,
            details.EmployeeId,
            details.DepartmentManagerId,
            details.BranchManagerId,
            EmployeePermissions.AttendanceManage,
            "regularization request",
            EmployeePermissions.LeaveManage);

        return userContext.GetUserId() ?? userContext.GetEmployeeId()
            ?? throw new ForbiddenException("Unable to identify the reviewing user.");
    }
}
