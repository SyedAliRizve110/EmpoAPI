using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Application.AuthService.DeleteUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Empo.EmloyeeService.Api.Controllers;

[Route("api/test")]
[ApiController]
[Authorize]
public class TestController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IWebHostEnvironment _env;

    public TestController(IMediator mediator, IWebHostEnvironment env)
    {
        _mediator = mediator;
        _env = env;
    }

    [HttpDelete("user/{userId:guid}")]
    [HasPermission(Permissions.UserDelete)]
    [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> DeleteUser([FromRoute] Guid userId)
    {
        if (!_env.IsDevelopment())
            return NotFound();

        var result = await _mediator.Send(DeleteUserCommand.Create(userId));
        return Ok(result);
    }
}
