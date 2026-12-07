namespace Empo.EmployeeService.Application.Employees.UserSummaries;

public class GetUserSummariesRequest
{
    public List<Guid> UserIds { get; set; } = new();
}
