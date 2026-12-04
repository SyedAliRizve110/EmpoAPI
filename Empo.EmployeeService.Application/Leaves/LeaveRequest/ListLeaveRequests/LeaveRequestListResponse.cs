namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.ListLeaveRequests;

public class LeaveRequestListResponse
{
    public List<LeaveRequestModel> Collection { get; set; } = new();
    public int TotalRecords { get; set; }
}
