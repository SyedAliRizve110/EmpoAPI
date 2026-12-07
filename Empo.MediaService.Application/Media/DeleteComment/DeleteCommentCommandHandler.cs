using Empo.BuildingBlocks.Application.Configuration;

namespace Empo.MediaService.Application.Media.DeleteComment;

public class DeleteCommentCommandHandler : ICommandHandler<DeleteCommentCommand, bool>
{
    private readonly IMediaService _mediaService;

    public DeleteCommentCommandHandler(IMediaService mediaService)
    {
        _mediaService = mediaService;
    }

    public async Task<bool> Handle(DeleteCommentCommand request, CancellationToken cancellationToken)
    {
        await _mediaService.DeleteCommentAsync(request.PostId, request.CommentId, request.CurrentUserId, request.IsModerator);
        return true;
    }
}
