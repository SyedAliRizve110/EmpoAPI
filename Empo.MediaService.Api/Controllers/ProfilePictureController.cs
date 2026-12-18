using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.MediaService.Application.ProfilePicture.Delete;
using Empo.MediaService.Application.ProfilePicture.Get;
using Empo.MediaService.Application.ProfilePicture.Upload;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;

namespace Empo.MediaService.Api.Controllers;

[Route("api/employee/{employeeId:guid}/profile-picture")]
[ApiController]
[Authorize]
public class ProfilePictureController : Controller
{
    private readonly IMediator _mediator;
    public ProfilePictureController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User identity not found in token."));

    private Guid? OwnEmployeeId
    {
        get
        {
            var val = User.FindFirstValue("EmployeeId");
            return Guid.TryParse(val, out var id) ? id : null;
        }
    }

    private bool CanAccessEmployee(Guid employeeId) =>
        (OwnEmployeeId.HasValue && employeeId == OwnEmployeeId.Value) ||
        User.Claims.Any(c => c.Type == "permission" && c.Value == EmployeePermissions.EmployeeManage);

    [Route("")]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [HasPermission(EmployeePermissions.EmployeeSelf, EmployeePermissions.EmployeeManage)]
    [ProducesResponseType(typeof(ProfilePictureResponse), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> UploadProfilePicture([FromRoute] Guid employeeId, [FromForm] UploadProfilePictureRequest request)
    {
        if (!CanAccessEmployee(employeeId))
            throw new ForbiddenException("You can only upload a profile picture for your own employee record.");

        var dto = await _mediator.Send(ProfilePictureCommand.Create(request, employeeId, CurrentUserId));
        return Ok(dto);
    }

    [Route("")]
    [HttpGet]
    [ProducesResponseType(typeof(ProfilePictureResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> GetProfilePicture([FromRoute] Guid employeeId)
    {
        var profilePicture = await _mediator.Send(GetProfilePictureQuery.Create(employeeId));
        if (profilePicture is null)
            return NotFound();

        return Ok(profilePicture);
    }

    [Route("")]
    [HttpDelete]
    [HasPermission(EmployeePermissions.EmployeeSelf, EmployeePermissions.EmployeeManage)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> DeleteProfilePicture([FromRoute] Guid employeeId)
    {
        if (!CanAccessEmployee(employeeId))
            throw new ForbiddenException("You can only delete your own profile picture.");

        await _mediator.Send(DeleteProfilePictureCommand.Create(employeeId));
        return NoContent();
    }
}