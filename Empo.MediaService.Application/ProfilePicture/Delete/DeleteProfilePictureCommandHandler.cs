using Empo.BuildingBlocks.Application.Configuration;

namespace Empo.MediaService.Application.ProfilePicture.Delete;

public class DeleteProfilePictureCommandHandler : ICommandHandler<DeleteProfilePictureCommand, bool>
{
    private readonly IProfilePictureService _service;

    public DeleteProfilePictureCommandHandler(IProfilePictureService service)
    {
        _service = service;
    }

    public async Task<bool> Handle(DeleteProfilePictureCommand command, CancellationToken cancellationToken)
    {
        return await _service.DeleteAsync(command.EmployeeId);
    }
}
