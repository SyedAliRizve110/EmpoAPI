using Empo.BuildingBlocks.Application.Contracts;
using Empo.MediaService.Application.Media.CreatePost;

namespace Empo.MediaService.Application.Media.UpdatePost;

public class UpdatePostCommand : CommandBase<PostModel>
{
    public Guid PostId { get; }
    public string? Text { get; }
    public Guid CurrentUserId { get; }

    private UpdatePostCommand(Guid postId, string? text, Guid currentUserId)
    {
        PostId = postId;
        Text = text;
        CurrentUserId = currentUserId;
    }

    public static UpdatePostCommand Create(Guid postId, UpdatePostRequest request, Guid currentUserId) =>
        new(postId, request?.Text, currentUserId);
}
