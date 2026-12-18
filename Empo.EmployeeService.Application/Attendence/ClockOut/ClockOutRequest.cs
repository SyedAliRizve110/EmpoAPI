using System.ComponentModel.DataAnnotations;

namespace Empo.EmployeeService.Application.Attendence.ClockOut;

public class ClockOutRequest
{
    [Required(ErrorMessage = "Id is required")]
    public Guid EmployeeId { get; set; }
    public string? ClockOutIP { get; set; }
    public string? ClockOutDevice { get; set; }

    [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90.")]
    public double? Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180.")]
    public double? Longitude { get; set; }
}