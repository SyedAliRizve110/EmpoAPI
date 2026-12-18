using System.ComponentModel.DataAnnotations;

namespace Empo.EmployeeService.Application.Attendence.Regularization.RejectRegularization;

public class RejectRegularizationRequest
{
    [MaxLength(500)]
    public string? RejectionReason { get; set; }
}
