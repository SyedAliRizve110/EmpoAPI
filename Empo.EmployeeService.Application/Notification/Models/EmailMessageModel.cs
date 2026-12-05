namespace Empo.EmployeeService.Application.Notification.Models;

public class EmailMessageModel
{
    public string To { get; set; } = string.Empty;
    public string? CC { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}
