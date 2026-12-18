using Empo.BuildingBlocks.Infrastructure.Data;

namespace Empo.MediaService.Infrastructure.Data.Entities.ProfilePicture;

public class ProfilePictureEntity : TenantEntityBase
{
    public Guid UserId { get; set; }
    public Guid EmployeeId { get; set; }
    public string Url { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string StorageKey { get; set; } = string.Empty;
}