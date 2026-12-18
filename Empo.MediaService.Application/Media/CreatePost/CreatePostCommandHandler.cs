using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.MediaService.Application.Enums;
using Microsoft.AspNetCore.Http;

namespace Empo.MediaService.Application.Media.CreatePost;

public class CreatePostCommandHandler : ICommandHandler<CreatePostCommand, PostModel>
{
    public IMediaService _service { get; }
    public CreatePostCommandHandler(IMediaService service)
    {
        _service = service;
    }

    public async Task<PostModel> Handle(CreatePostCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        var hasText = !string.IsNullOrWhiteSpace(request.Text);
        var hasMedia = request.MediaFiles is { Count: > 0 };
        if (!hasText && !hasMedia)
        {
            throw new MediaNotFoundException("Post must contain text or media.");
        }
        if (request.MediaFiles is { Count: > 3 })
        {
            throw new MediaCountException("Post must not contain more than three media files.");
        }
        if (!Enum.IsDefined(typeof(PostType), request.PostType))
        {
            throw new BadRequestException("Invalid post type.");
        }
        return await _service.CreatePostAsync(request, command._currentUserId);
    }
}
