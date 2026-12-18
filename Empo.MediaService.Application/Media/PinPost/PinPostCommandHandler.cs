using Empo.BuildingBlocks.Application.Configuration;

namespace Empo.MediaService.Application.Media.PinPost;

public class PinPostCommandHandler : ICommandHandler<PinPostCommand, bool>
{
    private readonly IMediaService _mediaService;

    public PinPostCommandHandler(IMediaService mediaService)
    {
        _mediaService = mediaService;
    }

    public Task<bool> Handle(PinPostCommand request, CancellationToken cancellationToken)
    {
        return _mediaService.TogglePinAsync(request.PostId);
    }
}
