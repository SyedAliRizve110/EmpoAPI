using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.MediaService.Application.Enums;

namespace Empo.MediaService.Infrastructure.Data.Entities.Media;

public class PostEntity : TenantEntityBase
{
    public Guid UserId { get; set; }
    public string? Text { get; set; }
    public PostType PostType { get; set; } = PostType.General;
    public bool IsPinned { get; set; } = false;
    public bool IsDeleted { get; set; }

    public ICollection<PostMediaEntity> Media { get; set; } = new List<PostMediaEntity>();
    public ICollection<PostCommentEntity> Comments { get; set; } = new List<PostCommentEntity>();
    public ICollection<PostLikeEntity> Likes { get; set; } = new List<PostLikeEntity>();
}
