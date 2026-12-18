using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.MediaService.Application.Media.AddComment;
using Empo.MediaService.Application.Media.CreatePost;
using Empo.MediaService.Application.Media.DeleteComment;
using Empo.MediaService.Application.Media.DeletePost;
using Empo.MediaService.Application.Media.GetComment;
using Empo.MediaService.Application.Media.GetFeed;
using Empo.MediaService.Application.Media.PinPost;
using Empo.MediaService.Application.Media.ToggleLike;
using Empo.MediaService.Application.Media.UpdatePost;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;

namespace Empo.MediaService.Api.Controllers;

[Route("api/post")]
[ApiController]
[Authorize]
public class MediaController : Controller
{
    private readonly IMediator _mediator;

    public MediaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User identity not found in token."));

    private bool HasPermission(string permission) =>
        User.Claims.Any(c => c.Type == "permission" && c.Value == permission);

    private bool IsModerator => HasPermission(MediaPermissions.PostModerate);

    [Route("")]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [HasPermission(MediaPermissions.PostPost)]
    [ProducesResponseType(typeof(PostMediaModel), (int)HttpStatusCode.Created)]
    public async Task<IActionResult> CreatePost([FromForm] CreatePostRequest request)
    {
        var dto = await _mediator.Send(CreatePostCommand.Create(request, CurrentUserId));
        return Ok(dto);
    }

    [Route("feed")]
    [HttpGet]
    [HasPermission(MediaPermissions.PostPost, MediaPermissions.PostModerate)]
    [ProducesResponseType(typeof(GetFeedResponse), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetFeed([FromQuery] GetFeedRequest request)
    {
        var dto = await _mediator.Send(GetFeedQuery.Create(request, CurrentUserId));
        return Ok(dto);
    }

    [Route("{postId}/like")]
    [HttpPost]
    [HasPermission(MediaPermissions.PostPost)]
    public async Task<IActionResult> ToggleLike([FromRoute] Guid postId)
    {
        var liked = await _mediator.Send(LikeCommand.Create(postId, CurrentUserId));
        return Ok(new { liked });
    }

    [Route("{postId}/comment")]
    [HttpPost]
    [HasPermission(MediaPermissions.PostPost)]
    [ProducesResponseType(typeof(CommentModel), (int)HttpStatusCode.Created)]
    public async Task<IActionResult> AddComment([FromRoute] Guid postId, [FromBody] CreateCommentRequest request)
    {
        var dto = await _mediator.Send(AddCommentCommand.Create(request, postId, CurrentUserId));
        return Ok(dto);
    }

    [Route("{postId}/comments")]
    [HttpGet]
    [HasPermission(MediaPermissions.PostPost, MediaPermissions.PostModerate)]
    [ProducesResponseType(typeof(List<CommentModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetComments([FromRoute] Guid postId)
    {
        var dto = await _mediator.Send(GetCommentQuery.Create(postId));
        return Ok(dto);
    }

    [Route("{postId}")]
    [HttpPut]
    [HasPermission(MediaPermissions.PostPost)]
    [ProducesResponseType(typeof(PostModel), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> UpdatePost([FromRoute] Guid postId, [FromBody] UpdatePostRequest request)
    {
        var dto = await _mediator.Send(UpdatePostCommand.Create(postId, request, CurrentUserId));
        return Ok(dto);
    }

    [Route("{postId}/comment/{commentId}")]
    [HttpDelete]
    [HasPermission(MediaPermissions.PostPost, MediaPermissions.PostModerate)]
    public async Task<IActionResult> DeleteComment([FromRoute] Guid postId, [FromRoute] Guid commentId)
    {
        await _mediator.Send(DeleteCommentCommand.Create(postId, commentId, CurrentUserId, IsModerator));
        return NoContent();
    }

    [Route("{postId}/pin")]
    [HttpPatch]
    [HasPermission(MediaPermissions.PostModerate)]
    public async Task<IActionResult> TogglePin([FromRoute] Guid postId)
    {
        var isPinned = await _mediator.Send(PinPostCommand.Create(postId));
        return Ok(new { postId, isPinned });
    }

    [Route("{postId}")]
    [HttpDelete]
    [HasPermission(MediaPermissions.PostPost, MediaPermissions.PostModerate)]
    public async Task<IActionResult> DeletePost([FromRoute] Guid postId)
    {
        await _mediator.Send(DeletePostCommand.Create(postId, CurrentUserId, IsModerator));
        return NoContent();
    }
}
