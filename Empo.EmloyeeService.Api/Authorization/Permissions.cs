namespace Empo.EmloyeeService.Api.Authorization;

// Central list of every permission string in the system.
public static class Permissions
{
    #region Employee
    public const string EmployeeCreate = "Employee.Create";
    public const string EmployeeGet = "Employee.Get";
    public const string EmployeeUpdate = "Employee.Update";
    public const string EmployeeList = "Employee.List";
    #endregion

    #region Attendence
    public const string AttendenceClockIn = "Attendence.ClockIn";
    public const string AttendenceClockOut = "Attendence.ClockOut";
    public const string AttendenceList = "Attendence.List";
    public const string AttendenceActive = "Attendence.Active-Employee";
    #endregion

    #region Branch
    public const string BranchCreate = "Branch.Create";
    public const string BranchGet = "Branch.Get";
    public const string BranchUpdate = "Branch.Update";
    public const string BranchList = "Branch.List";
    public const string BranchEmployeeList = "Branch.Employee-List";
    public const string BranchAssignEmoloyee = "Branch.Assign-Employee";
    public const string BranchAssignManager = "Branch.Assign-Manager";
    #endregion

    #region Department
    public const string DepartmentCreate = "Department.Create";
    public const string DepartmentGet = "Department.Get";
    public const string DepartmentUpdate = "Department.Update";
    public const string DepartmentList = "Department.List";
    public const string DepartmentEmployeeList = "Department.Employee-List";
    public const string DepartmentAssignEmoloyee = "Department.Assign-Employee";
    public const string DepartmentAssignManager = "Department.Assign-Manager";
    #endregion

    #region Designation
    public const string DesignationCreate = "Designation.Create";
    public const string DesignationGet = "Designation.Get";
    public const string DesignationUpdate = "Designation.Update";
    public const string DesignationList = "Designation.List";
    public const string DesignationEmployeeList = "Designation.Employee-List";
    public const string DesignationAssignDesignation = "Designation.Assign-Designation";
    #endregion

    #region Permission
    public const string PermissionCreate = "Permission.Create";
    public const string PermissionList = "Permission.List";
    #endregion

    #region Role
    public const string RoleCreate = "Role.Create";
    public const string RoleGet = "Role.Get";
    public const string RoleUpdate = "Role.Update";
    public const string RoleList = "Role.List";
    public const string RoleStatus = "Role.Status";
    public const string AssignPermission = "Role.Assign-Permission";
    public const string RevokePermission = "Role.Revoke-Permission";
    public const string AssignUser = "Role.Assign-User";
    #endregion

    #region EmployeeBankDetails
    public const string EmployeeBankCreate = "EmployeeBank.Create";
    public const string EmployeeBankUpdate = "EmployeeBank.Update";
    public const string EmployeeBankGet = "EmployeeBank.Get";
    #endregion

    #region EmployeeWorkHistory
    public const string WorkHistoryCreate = "WorkHistory.Create";
    public const string WorkHistoryUpdate = "WorkHistory.Update";
    public const string WorkHistoryGet = "WorkHistory.Get";
    #endregion

    #region EmployeeEducation
    public const string EmployeeEducationCreate = "EmployeeEducation.Create";
    public const string EmployeeEducationUpdate = "EmployeeEducation.Update";
    public const string EmployeeEducationGet = "EmployeeEducation.Get";
    #endregion

    #region Media Post
    public const string PostCreate = "Post.Create";
    public const string PostView = "Post.View";
    public const string PostModerate = "Post.Moderate";
    public const string PostLike = "Post.Like";
    public const string PostComment = "Post.Comment";
    public const string PostDelete = "Post.Delete";
    #endregion

    #region Document
    public const string EmployeeDocumentManageAny = "Document.Manage";
    public const string EmployeeDocumentUpload = "Document.Upload";
    public const string EmployeeDocumentGet = "Document.Get";
    public const string EmployeeDocumentDelete = "Document.Delete";
    #endregion

    #region LeavType
    public const string LeaveTypeManage = "LeaveType.Manage";
    public const string LeaveTypeGet = "LeaveType.Get";
    #endregion

    #region LeaveBalance
    public const string LeaveBalanceGet = "LeaveBalance.Get";
    public const string LeaveBalancAdd = "LeaveBalance.Add";
    public const string LeaveBalanceAdjust = "LeaveBalance.Adjust";
    public const string LeaveBalanceInitialize = "LeaveBalance.Initialize";
    public const string LeaveBalanceList = "LeaveBalance.List";
    #endregion

    #region LeaveRequest
    public const string LeaveRequestApply = "LeaveRequest.Apply";
    public const string LeaveRequestGet = "LeaveRequest.Get";
    public const string LeaveRequestHistory = "LeaveRequest.History";
    public const string LeaveRequestManager = "LeaveRequest.Manager";
    public const string LeaveRequestList = "LeaveRequest.List";
    public const string LeaveRequestApprove = "LeaveRequest.Approve";
    public const string LeaveRequestReject = "LeaveRequest.Reject";
    public const string LeaveRequestCancel = "LeaveRequest.Cancel";
    #endregion

    #region Holiday
    public const string HolidayCreate = "Holiday.Create";
    public const string HolidayUpdate = "Holiday.Update";
    public const string HolidayDelete = "Holiday.Delete";
    public const string HolidayList = "Holiday.List";
    #endregion

    #region User
    public const string UserDelete = "User.Delete";
    #endregion
}
