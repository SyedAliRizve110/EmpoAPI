using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Application.AuthService.GetUserList;
using Empo.EmployeeService.Application.AuthService.UpdateUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Empo.EmloyeeService.Api.Controllers;

[Route("api/user")]
[ApiController]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("list")]
    [HttpPost]
    [HasPermission(Permissions.UserManage)]
    [ProducesResponseType(typeof(UserListResponse), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetUserListAsync([FromBody] UserListRequest request)
    {
        var result = await _mediator.Send(GetUserListQuery.Create(request));
        return Ok(result);
    }

    [Route("{userId:guid}/status")]
    [HttpPatch]
    [HasPermission(Permissions.UserManage)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> UpdateUserStatusAsync([FromRoute] Guid userId, [FromBody] UpdateUserStatusRequest request)
    {
        await _mediator.Send(UpdateUserStatusCommand.Create(userId, request));
        return NoContent();
    }
}
