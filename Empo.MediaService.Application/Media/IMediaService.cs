using Empo.MediaService.Application.Media.CreatePost;

namespace Empo.MediaService.Application.Media;

public interface IMediaService
{
    Task<PostModel> CreatePostAsync(CreatePostRequest request, Guid currentUserId);
    Task<GetFeedResponse> GetFeedAsync(GetFeedRequest request, Guid currentUserId);
    Task<bool> ToggleLikeAsync(Guid postId, Guid currentUserId);
    Task<CommentModel> AddCommentAsync(CreateCommentRequest request, Guid postId, Guid currentUserId);
    Task<List<CommentModel>> GetCommentsAsync(Guid postId);
    Task DeletePostAsync(Guid postId, Guid currentUserId, bool isModerator);
    Task<PostModel> UpdatePostAsync(Guid postId, string? text, Guid currentUserId);
    Task<bool> TogglePinAsync(Guid postId);
    Task DeleteCommentAsync(Guid postId, Guid commentId, Guid currentUserId, bool isModerator);
}
