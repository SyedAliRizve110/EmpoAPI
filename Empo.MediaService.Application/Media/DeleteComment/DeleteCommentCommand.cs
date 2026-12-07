using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.MediaService.Application.Media.DeleteComment;

public class DeleteCommentCommand : CommandBase<bool>
{
    public Guid PostId { get; }
    public Guid CommentId { get; }
    public Guid CurrentUserId { get; }
    public bool IsModerator { get; }

    private DeleteCommentCommand(Guid postId, Guid commentId, Guid currentUserId, bool isModerator)
    {
        PostId = postId;
        CommentId = commentId;
        CurrentUserId = currentUserId;
        IsModerator = isModerator;
    }

    public static DeleteCommentCommand Create(Guid postId, Guid commentId, Guid currentUserId, bool isModerator) =>
        new(postId, commentId, currentUserId, isModerator);
}
