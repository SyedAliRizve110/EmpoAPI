using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.MediaService.Application.ProfilePicture.Upload;

public class ProfilePictureCommand : CommandBase<ProfilePictureResponse>
{
    public UploadProfilePictureRequest _request { get; set; } = null!;
    public Guid _currentUserId { get; set; }
    public Guid employeeId { get; set; }

    public static ProfilePictureCommand Create(UploadProfilePictureRequest request, Guid employeeId, Guid currentUserId)
    {
        return new ProfilePictureCommand
        {
            _request = request,
            employeeId = employeeId,
            _currentUserId = currentUserId,
        };
    }
}