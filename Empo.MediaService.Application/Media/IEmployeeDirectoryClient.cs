namespace Empo.MediaService.Application.Media;

public class UserSummaryDto
{
    public Guid UserId { get; set; }
    public Guid? EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public interface IEmployeeDirectoryClient
{
    Task<Dictionary<Guid, UserSummaryDto>> GetUserSummariesAsync(
        IEnumerable<Guid> userIds,
        CancellationToken cancellationToken = default);
}
