using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.MediaService.Application.Media.PinPost;

public class PinPostCommand : CommandBase<bool>
{
    public Guid PostId { get; }

    private PinPostCommand(Guid postId)
    {
        PostId = postId;
    }

    public static PinPostCommand Create(Guid postId) => new(postId);
}
