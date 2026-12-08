using Microsoft.AspNetCore.Http;

namespace Empo.MediaService.Application.ProfilePicture.Upload;

public class UploadProfilePictureRequest
{
    public IFormFile File { get; set; } = null!;
}
