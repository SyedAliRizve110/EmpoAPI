using Empo.BuildingBlocks.Application.Configuration;
using Empo.MediaService.Application.Media.CreatePost;

namespace Empo.MediaService.Application.Media.UpdatePost;

public class UpdatePostCommandHandler : ICommandHandler<UpdatePostCommand, PostModel>
{
    private readonly IMediaService _mediaService;

    public UpdatePostCommandHandler(IMediaService mediaService)
    {
        _mediaService = mediaService;
    }

    public Task<PostModel> Handle(UpdatePostCommand request, CancellationToken cancellationToken)
    {
        return _mediaService.UpdatePostAsync(request.PostId, request.Text, request.CurrentUserId);
    }
}
