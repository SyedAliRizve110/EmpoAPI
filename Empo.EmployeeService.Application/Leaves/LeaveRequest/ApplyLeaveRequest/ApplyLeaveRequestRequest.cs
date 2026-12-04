using System.ComponentModel.DataAnnotations;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.ApplyLeaveRequest;

public class ApplyLeaveRequestRequest
{
    [Required(ErrorMessage = "LeaveTypeId is required")]
    public Guid LeaveTypeId { get; set; }

    [Required(ErrorMessage = "StartDate is required")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "EndDate is required")]
    public DateTime EndDate { get; set; }

    public decimal? NumberOfDays { get; set; }

    public bool IsHalfDay { get; set; } = false;

    public string? Reason { get; set; }
}
