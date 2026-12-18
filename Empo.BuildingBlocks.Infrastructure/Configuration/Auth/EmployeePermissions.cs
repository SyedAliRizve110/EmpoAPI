namespace Empo.BuildingBlocks.Infrastructure.Configuration.Auth;

public class EmployeePermissions : MediaPermissions
{
    #region Employees & Profiles
    public const string EmployeeDirectory = "Employee.Directory";
    public const string EmployeeSelf = "Employee.Self";
    public const string EmployeeManage = "Employee.Manage";
    #endregion

    #region Attendance
    public const string AttendanceSelf = "Attendance.Self";
    public const string AttendanceManage = "Attendance.Manage";
    #endregion

    #region Team Approvals
    public const string TeamManage = "Team.Manage";
    #endregion

    #region Leaves
    public const string LeaveSelf = "Leave.Self";
    public const string LeaveManage = "Leave.Manage";
    #endregion
}
