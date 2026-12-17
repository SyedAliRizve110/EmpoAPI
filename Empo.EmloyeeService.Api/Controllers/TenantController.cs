using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Application.AuthService.Login;
using Empo.EmployeeService.Application.Tenant.GetCurrentTenant;
using Empo.EmployeeService.Application.Tenant.Models;
using Empo.EmployeeService.Application.Tenant.RegisterTenant;
using Empo.EmployeeService.Application.Tenant.RequestRegistrationOtp;
using Empo.EmployeeService.Application.Tenant.UpdateCurrentTenant;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Empo.EmloyeeService.Api.Controllers;

[Route("api/tenant")]
[ApiController]
public class TenantController : ControllerBase
{
    private readonly IMediator _mediator;

    public TenantController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AllowAnonymous]
    [HttpPost("register/request-otp")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    public async Task<IActionResult> RequestRegistrationOtpAsync([FromBody] RequestTenantRegistrationOtpRequest request)
    {
        await _mediator.Send(RequestTenantRegistrationOtpCommand.Create(request));
        return Ok(new { message = "Verification OTP sent to your email." });
    }

    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(LoginResponse), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> RegisterAsync([FromBody] RegisterTenantRequest request)
    {
        var response = await _mediator.Send(RegisterTenantCommand.Create(request));
        return Ok(response);
    }

    [Authorize]
    [HttpGet("current")]
    [ProducesResponseType(typeof(TenantModel), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetCurrentAsync()
    {
        var tenant = await _mediator.Send(GetCurrentTenantQuery.Create());
        return Ok(tenant);
    }

    [Authorize]
    [HttpPut("current")]
    [HasPermission(Permissions.TenantManage)]
    [ProducesResponseType(typeof(TenantModel), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> UpdateCurrentAsync([FromBody] UpdateTenantRequest request)
    {
        var tenant = await _mediator.Send(UpdateCurrentTenantCommand.Create(request));
        return Ok(tenant);
    }
}
