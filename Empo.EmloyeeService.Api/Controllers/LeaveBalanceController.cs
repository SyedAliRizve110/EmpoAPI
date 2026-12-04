using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Application.Leaves.LeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.AddLeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.AdjustLeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.GetLeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.InitializeLeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.ListLeaveBalance;
using Empo.EmployeeService.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Empo.EmloyeeService.Api.Controllers;

[Route("api/leave-balance")]
[ApiController]
[Authorize]
public class LeaveBalanceController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeaveBalanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("{employeeId}")]
    [HttpGet]
    [HasPermission(Permissions.LeaveBalanceGet)]
    [ProducesResponseType(typeof(List<LeaveBalanceModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetLeaveBalancesAsync([FromRoute] Guid employeeId, [FromQuery] int? year)
    {
        var balances = await _mediator.Send(GetLeaveBalanceQuery.Create(employeeId, year));
        return Ok(balances);
    }

    [Route("")]
    [HttpPost]
    [HasPermission(Permissions.LeaveBalancAdd)]
    [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> AddLeaveBalanceAsync([FromBody] AddLeaveBalanceRequest request)
    {
        var dto = await _mediator.Send(AddLeaveBalanceCommand.Create(request));
        return Ok(dto);
    }

    [Route("adjust")]
    [HttpPut]
    [HasPermission(Permissions.LeaveBalanceAdjust)]
    [ProducesResponseType(typeof(LeaveBalanceDto), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> AdjustLeaveBalanceAsync([FromBody] AdjustLeaveBalanceRequest request)
    {
        var dto = await _mediator.Send(AdjustLeaveBalanceCommand.Create(request));
        return Ok(dto);
    }

    [Route("initialize")]
    [HttpPost]
    [HasPermission(Permissions.LeaveBalanceInitialize)]
    [ProducesResponseType(typeof(InitializeLeaveBalanceResponse), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> InitializeLeaveBalanceAsync([FromBody] InitializeLeaveBalanceRequest request)
    {
        var result = await _mediator.Send(InitializeLeaveBalanceCommand.Create(request));
        return Ok(result);
    }

    [Route("list")]
    [HttpPost]
    [HasPermission(Permissions.LeaveBalanceList)]
    [ProducesResponseType(typeof(LeaveBalanceListResponse), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetLeaveBalanceListAsync([FromBody] LeaveBalanceListRequest request)
    {
        var result = await _mediator.Send(LeaveBalanceListQuery.Create(request));
        return Ok(result);
    }
}
