using Empo.BuildingBlocks.Application.Configuration;

namespace Empo.MediaService.Application.ProfilePicture.Upload;

public class ProfilePictureCommandHandler : ICommandHandler<ProfilePictureCommand, ProfilePictureResponse>
{
    public IProfilePictureService _service { get; }
    public ProfilePictureCommandHandler(IProfilePictureService service)
    {
        _service = service;
    }
    public async Task<ProfilePictureResponse> Handle(ProfilePictureCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        return await _service.UploadAsync(command.employeeId, request, command._currentUserId);
    }
}
