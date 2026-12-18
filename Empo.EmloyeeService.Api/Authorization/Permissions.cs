using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;

namespace Empo.EmloyeeService.Api.Authorization;

/// <summary>
/// Central user-driven permission definitions seeded at startup.
/// </summary>
public class Permissions : EmployeePermissions
{
    #region Holidays
    public const string HolidayView = "Holiday.View";
    public const string HolidayManage = "Holiday.Manage";
    #endregion

    #region Organization Structure
    public const string OrganizationView = "Organization.View";
    public const string OrganizationManage = "Organization.Manage";
    #endregion

    #region Security & Workspace
    public const string RoleManage = "Role.Manage";
    public const string UserManage = "User.Manage";
    public const string TenantManage = "Tenant.Manage";
    #endregion

    public static IReadOnlyDictionary<string, string> Descriptions { get; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [PostPost] = "View feed, create/edit/delete own posts, like, and comment",
            [PostModerate] = "Pin/unpin posts and delete any employee's post or comment",
            [DocumentSelf] = "Upload, view, and download own employee documents",
            [DocumentManage] = "View, upload, download, verify, and delete any employee's documents",
            [EmployeeDirectory] = "Search and browse the company employee directory and team roster",
            [EmployeeSelf] = "View and update own profile, avatar, bank details, education, and view own work history",
            [EmployeeManage] = "Onboard/deactivate employees and manage all employees' profile, bank, education, and work history",
            [AttendanceSelf] = "Clock in/out, view own attendance logs and summary, and submit regularization",
            [AttendanceManage] = "View all employees' attendance, active roster, and manage any regularization",
            [TeamManage] = "View direct reportees' attendance board and approve/reject their leave and attendance regularizations",
            [LeaveSelf] = "View leave types and own balances, apply for leave, and cancel own requests",
            [LeaveManage] = "Manage leave types, initialize/adjust balances, and view or act on all company leave requests",
            [HolidayView] = "View company holiday calendar",
            [HolidayManage] = "Create, edit, delete, and initialize company holidays",
            [OrganizationView] = "View branches, departments, designations, and their assigned employees",
            [OrganizationManage] = "Create/edit branches, departments, designations, and assign employees or managers",
            [RoleManage] = "Create/edit roles, toggle role status, and configure role permissions",
            [UserManage] = "View user accounts, assign roles, and suspend/activate accounts",
            [TenantManage] = "Manage company workspace settings, timezone, and onboarding setup"
        };
}
