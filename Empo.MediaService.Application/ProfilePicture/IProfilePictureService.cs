using Empo.MediaService.Application.ProfilePicture.Upload;

namespace Empo.MediaService.Application.ProfilePicture;

public interface IProfilePictureService
{
    Task<ProfilePictureResponse> UploadAsync(Guid employeeId, UploadProfilePictureRequest request, Guid userId);
    Task<ProfilePictureResponse?> GetByEmployeeIdAsync(Guid employeeId);
    Task<bool> DeleteAsync(Guid employeeId);
}