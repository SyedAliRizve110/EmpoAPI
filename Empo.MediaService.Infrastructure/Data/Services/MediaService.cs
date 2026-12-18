using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Infrastructure.Data.Services;
using Empo.MediaService.Application.Enums;
using Empo.MediaService.Application.Media;
using Empo.MediaService.Application.Media.CreatePost;
using Empo.MediaService.Infrastructure.Data.Entities.Media;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace Empo.MediaService.Infrastructure.Data.Services;

public class MediaService : IMediaService
{
    private readonly MediaContext _dbContext;
    private readonly IFileStorageService _storage;
    private readonly IEmployeeDirectoryClient _employeeDirectory;
    private readonly IUserContextService _userContext;

    private const string MediaContainer = "post-media";
    private const long MaxFileSizeBytes = 50 * 1024 * 1024;
    private static readonly string[] AllowedImageTypes = { "image/jpeg", "image/png", "image/gif" };
    private static readonly string[] AllowedVideoTypes = { "video/mp4", "video/quicktime", "video/webm" };

    public MediaService(
        MediaContext dbContext,
        IFileStorageService storage,
        IEmployeeDirectoryClient employeeDirectory,
        IUserContextService userContext)
    {
        _dbContext = dbContext;
        _storage = storage;
        _employeeDirectory = employeeDirectory;
        _userContext = userContext;
    }
    public async Task<CommentModel> AddCommentAsync(CreateCommentRequest request, Guid postId, Guid currentUserId)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
            throw new BadRequestException("Comment text cannot be empty.");

        var postExists = await _dbContext.Post.AnyAsync(p => p.Id == postId && !p.IsDeleted);

        if (!postExists)
            throw new NotFoundException("Post", postId);

        var comment = new PostCommentEntity
        {
            PostId = postId,
            UserId = currentUserId,
            Text = request.Text
        };

        _dbContext.PostComment.Add(comment);
        await _dbContext.SaveChangesAsync();

        var summaries = await _employeeDirectory.GetUserSummariesAsync(new[] { currentUserId });
        summaries.TryGetValue(currentUserId, out var user);

        return new CommentModel
        {
            Id = comment.Id,
            UserId = comment.UserId,
            EmployeeId = user?.EmployeeId,
            CommentedByName = user?.FullName ?? string.Empty,
            Text = comment.Text,
            CreatedAt = comment.DateCreated
        };
    }

    public async Task<PostModel> CreatePostAsync(CreatePostRequest request, Guid currentUserId)
    {
        var hasText = !string.IsNullOrWhiteSpace(request.Text);
        var hasMedia = request.MediaFiles is { Count: > 0 };

        var post = new PostEntity
        {
            Id = Guid.NewGuid(),
            UserId = currentUserId,
            Text = request.Text,
            PostType = request.PostType,
            IsPinned = false
        };

        if (hasMedia)
        {
            int order = 0;
            foreach (var file in request.MediaFiles)
            {
                ValidateMediaFile(file);
                var mediaType = AllowedImageTypes.Contains(file.ContentType) ? MediaType.Image
                    : AllowedVideoTypes.Contains(file.ContentType) ? MediaType.Video
                    : throw new BadRequestException($"File type '{file.ContentType}' is not allowed.");

                await using var stream = file.OpenReadStream();
                var tenantPrefix = _userContext.GetTenantId()?.ToString("N") ?? "default";
                var stored = await _storage.SaveAsync(stream, file.FileName, file.ContentType, $"{tenantPrefix}/{MediaContainer}");

                post.Media.Add(new PostMediaEntity
                {
                    Id = Guid.NewGuid(),
                    PostId = post.Id,
                    MediaType = mediaType,
                    StorageKey = stored.StorageKey,
                    Url = stored.PublicUrl,
                    ContentType = stored.ContentType,
                    SizeInBytes = stored.SizeInBytes,
                    SortOrder = order++,
                });
            }
        }

        _dbContext.Post.Add(post);
        await _dbContext.SaveChangesAsync();

        var summaries = await _employeeDirectory.GetUserSummariesAsync(new[] { currentUserId });
        summaries.TryGetValue(currentUserId, out var user);

        return MapToPostModel(post, user, currentUserId);
    }

    private static void ValidateMediaFile(IFormFile file)
    {
        if (file.Length == 0)
            throw new BadHttpRequestException("upload file is empty");

        if (file.Length > MaxFileSizeBytes)
            throw new MediaSizeException($"File '{file.FileName}' exceeds the 50 MB limit.");
        var isAllowed = AllowedImageTypes.Contains(file.ContentType) || AllowedVideoTypes.Contains(file.ContentType);
        if (!isAllowed)
            throw new MediaTypeException($"File type '{file.ContentType}' is not allowed.");
    }

    public async Task DeletePostAsync(Guid postId, Guid currentUserId, bool isModerator)
    {
        var post = await _dbContext.Post.FirstOrDefaultAsync(p => p.Id == postId && !p.IsDeleted);
        if (post is null)
            throw new NotFoundException("Post", postId);
        if (post.UserId != currentUserId && !isModerator)
            throw new ForbiddenException("You can only delete your own posts");
        post.IsDeleted = true;
        await _dbContext.SaveChangesAsync();
        foreach (var old in post.Media)
        {
            if (!string.IsNullOrWhiteSpace(old.StorageKey))
            {
                try { await _storage.DeleteAsync(old.StorageKey); } catch { /* best-effort cleanup */ }
            }
        }
    }

    public async Task<List<CommentModel>> GetCommentsAsync(Guid postId)
    {
        var comments = await _dbContext.PostComment
            .Where(c => c.PostId == postId && !c.IsDeleted)
            .OrderBy(c => c.DateCreated)
            .Select(c => new CommentModel
            {
                Id = c.Id,
                UserId = c.UserId,
                Text = c.Text,
                CreatedAt = c.DateCreated
            }).ToListAsync();

        if (comments.Count > 0)
        {
            var summaries = await _employeeDirectory.GetUserSummariesAsync(comments.Select(c => c.UserId));
            foreach (var comment in comments)
            {
                if (summaries.TryGetValue(comment.UserId, out var user))
                {
                    comment.EmployeeId = user.EmployeeId;
                    comment.CommentedByName = user.FullName;
                }
            }
        }

        return comments;
    }

    public async Task<GetFeedResponse> GetFeedAsync(GetFeedRequest request, Guid currentUserId)
    {
        var query = _dbContext.Post
            .Where(p => !p.IsDeleted)
            .OrderByDescending(p => p.IsPinned)
            .ThenByDescending(p => p.DateCreated);

        var totalCount = await query.CountAsync();

        var posts = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new PostModel
            {
                Id = p.Id,
                UserId = p.UserId,
                Text = p.Text,
                PostType = p.PostType.ToString(),
                IsPinned = p.IsPinned,
                Media = p.Media
                .OrderBy(m => m.SortOrder)
                .Select(m => new PostMediaModel
                {
                    Id = m.Id,
                    MediaType = m.MediaType.ToString(),
                    Url = m.Url,
                    SortOrder = m.SortOrder
                }).ToList(),
                LikeCount = p.Likes.Count,
                CommentCount = p.Comments.Count(c => !c.IsDeleted),
                IsLikedByCurrentUser = p.Likes.Any(l => l.UserId == currentUserId),
                CreatedAt = p.DateCreated
            }).ToListAsync();

        if (posts.Count > 0)
        {
            var summaries = await _employeeDirectory.GetUserSummariesAsync(posts.Select(p => p.UserId));
            foreach (var post in posts)
            {
                if (summaries.TryGetValue(post.UserId, out var user))
                {
                    post.EmployeeId = user.EmployeeId;
                    post.PostedByName = user.FullName;
                }
            }
        }

        return new GetFeedResponse
        {
            Posts = posts,
            TotalCount = totalCount,
            HasMore = request.PageNumber * request.PageSize < totalCount,
        };
    }

    public async Task<PostModel> UpdatePostAsync(Guid postId, string? text, Guid currentUserId)
    {
        var post = await _dbContext.Post
            .Include(p => p.Media)
            .Include(p => p.Likes)
            .Include(p => p.Comments)
            .FirstOrDefaultAsync(p => p.Id == postId && !p.IsDeleted);

        if (post is null)
            throw new NotFoundException("Post", postId);

        if (post.UserId != currentUserId)
            throw new ForbiddenException("You can only edit your own posts");

        post.Text = text;
        await _dbContext.SaveChangesAsync();

        var summaries = await _employeeDirectory.GetUserSummariesAsync(new[] { post.UserId });
        summaries.TryGetValue(post.UserId, out var user);

        return MapToPostModel(post, user, currentUserId);
    }

    public async Task<bool> TogglePinAsync(Guid postId)
    {
        var post = await _dbContext.Post.FirstOrDefaultAsync(p => p.Id == postId && !p.IsDeleted);
        if (post is null)
            throw new NotFoundException("Post", postId);

        if (post.IsPinned)
        {
            post.IsPinned = false;
        }
        else
        {
            var currentlyPinned = await _dbContext.Post
                .Where(p => p.IsPinned && !p.IsDeleted && p.Id != postId)
                .ToListAsync();

            foreach (var existing in currentlyPinned)
            {
                existing.IsPinned = false;
            }

            post.IsPinned = true;
        }

        await _dbContext.SaveChangesAsync();
        return post.IsPinned;
    }

    private static PostModel MapToPostModel(PostEntity post, UserSummaryDto? user, Guid currentUserId)
    {
        return new PostModel
        {
            Id = post.Id,
            UserId = post.UserId,
            EmployeeId = user?.EmployeeId,
            PostedByName = user?.FullName ?? string.Empty,
            Text = post.Text,
            PostType = post.PostType.ToString(),
            IsPinned = post.IsPinned,
            Media = post.Media
                .OrderBy(m => m.SortOrder)
                .Select(m => new PostMediaModel
                {
                    Id = m.Id,
                    MediaType = m.MediaType.ToString(),
                    Url = m.Url,
                    SortOrder = m.SortOrder
                }).ToList(),
            LikeCount = post.Likes.Count,
            CommentCount = post.Comments.Count(c => !c.IsDeleted),
            IsLikedByCurrentUser = post.Likes.Any(l => l.UserId == currentUserId),
            CreatedAt = post.DateCreated
        };
    }

    public async Task DeleteCommentAsync(Guid postId, Guid commentId, Guid currentUserId, bool isModerator)
    {
        var comment = await _dbContext.PostComment
            .FirstOrDefaultAsync(c => c.Id == commentId && c.PostId == postId && !c.IsDeleted);

        if (comment is null)
            throw new NotFoundException("Comment", commentId);

        if (comment.UserId != currentUserId && !isModerator)
            throw new ForbiddenException("You can only delete your own comments");

        comment.IsDeleted = true;
        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> ToggleLikeAsync(Guid postId, Guid currentUserId)
    {
        var postExists = await _dbContext.Post.AnyAsync(p => p.Id == postId && !p.IsDeleted);
        if (!postExists)
            throw new NotFoundException("Post", postId);

        var existingLike = await _dbContext.PostLike.FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == currentUserId);

        if (existingLike != null)
        {
            _dbContext.PostLike.Remove(existingLike);
            await _dbContext.SaveChangesAsync();
            return false;
        }

        _dbContext.PostLike.Add(new PostLikeEntity
        {
            PostId = postId,
            UserId = currentUserId
        });
        await _dbContext.SaveChangesAsync();
        return true;
    }
}
