using System.ComponentModel.DataAnnotations;

namespace Empo.EmployeeService.Application.Attendence.Regularization.SubmitRegularization;

public class SubmitRegularizationRequest
{
    public Guid? EmployeeId { get; set; }
    public Guid? AttendanceId { get; set; }

    [Required]
    public DateOnly Date { get; set; }

    [Required]
    public TimeOnly ClockInTime { get; set; }

    [Required]
    public TimeOnly ClockOutTime { get; set; }

    [Required(ErrorMessage = "Reason is required.")]
    [MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
}
