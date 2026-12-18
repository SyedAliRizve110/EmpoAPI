using System.ComponentModel.DataAnnotations;
using Empo.BuildingBlocks.Infrastructure.Data;

namespace Empo.EmployeeService.Infrastructure.Data.Entities.User;

public class EmailVerificationOtpEntity : EntityBase
{
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(128)]
    public string OtpHash { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
    public int AttemptCount { get; set; }
    public bool IsUsed { get; set; }
}
