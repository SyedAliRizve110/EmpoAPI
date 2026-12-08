namespace Empo.MediaService.Application.ProfilePicture.Upload;

public class ProfilePictureResponse
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid UserId { get; set; }
    public string Url { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
}
