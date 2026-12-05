using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Application.AuthService.DeleteUser;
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

    [HttpDelete("{userId:guid}")]
    [HasPermission(Permissions.UserDelete)]
    [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> DeleteUser([FromRoute] Guid userId)
    {
        var result = await _mediator.Send(DeleteUserCommand.Create(userId));
        return Ok(result);
    }
}
