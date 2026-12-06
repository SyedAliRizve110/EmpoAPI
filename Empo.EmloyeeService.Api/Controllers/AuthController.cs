using Empo.EmployeeService.Application.AuthService.ChangePassword;
using Empo.EmployeeService.Application.AuthService.ForgotPassword;
using Empo.EmployeeService.Application.AuthService.ForgotPassword.RequestOtp;
using Empo.EmployeeService.Application.AuthService.Login;
using Empo.EmployeeService.Application.AuthService.Logout;
using Empo.EmployeeService.Application.AuthService.RefreshToken;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Empo.EmloyeeService.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : Controller
{
    private readonly IMediator _mediator;
    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("login")]
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> Login([FromBody] LoginRequest model)
    {
        var response = await _mediator.Send(LoginCommand.Create(model));
        return Ok(response);
    }

    [Route("refresh-token")]
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest model)
    {
        var response = await _mediator.Send(RefreshTokenCommand.Create(model));
        return Ok(response);
    }

    [Route("logout")]
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest? model = null)
    {
        await _mediator.Send(LogoutCommand.Create(model));
        return NoContent();
    }

    [Route("change-password")]
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest model)
    {
        await _mediator.Send(ChangePasswordCommand.Create(model));
        return Ok(new { message = "Password changed successfully." });
    }

    [Route("forgot-password/request-otp")]
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> RequestPasswordResetOtp([FromBody] RequestPasswordResetOtpRequest model)
    {
        await _mediator.Send(RequestPasswordResetOtpCommand.Create(model));
        return Ok(new { message = "If an account exists for this email, a password reset OTP has been sent." });
    }

    [Route("forgot-password")]
    [HttpPatch]
    [AllowAnonymous]
    [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> UpdatePassword([FromBody] ForgotPasswordRequest model)
    {
        var response = await _mediator.Send(ForgotPasswordCommand.Create(model));
        return Ok(response);
    }
}
