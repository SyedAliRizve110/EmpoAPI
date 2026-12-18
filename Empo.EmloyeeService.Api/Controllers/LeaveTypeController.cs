using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Application.Leaves.LeaveType;
using Empo.EmployeeService.Application.Leaves.LeaveType.CreateLeaveType;
using Empo.EmployeeService.Application.Leaves.LeaveType.GetActiveLeaveTypes;
using Empo.EmployeeService.Application.Leaves.LeaveType.GetLeaveType;
using Empo.EmployeeService.Application.Leaves.LeaveType.ListLeaveType;
using Empo.EmployeeService.Application.Leaves.LeaveType.UpdateLeaveType;
using Empo.EmployeeService.Application.Leaves.LeaveType.UpdateLeaveTypeStatus;
using Empo.EmployeeService.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Empo.EmloyeeService.Api.Controllers;

[Route("api/leave-type")]
[ApiController]
[Authorize]
public class LeaveTypeController : ControllerBase
{
    public IMediator _mediator { get; }
    public LeaveTypeController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [Route("")]
    [HttpPost]
    [HasPermission(Permissions.LeaveManage)]
    [ProducesResponseType(typeof(LeaveTypeDto), (int)HttpStatusCode.Created)]
    public async Task<IActionResult> CreateLeaveType([FromBody] CreateLeaveTypeRequest request)
    {
        var dto = await _mediator.Send(CreateLeaveTypeCommand.Create(request));
        return Ok(dto);
    }

    [Route("")]
    [HttpPut]
    [HasPermission(Permissions.LeaveManage)]
    [ProducesResponseType(typeof(LeaveTypeDto), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> UpdateLeaveType([FromBody] LeaveTypeRequestModel request)
    {
        var dto = await _mediator.Send(UpdateLeaveTypeCommand.Create(request));
        return Ok(dto);
    }

    [Route("active")]
    [HttpGet]
    [HasPermission(Permissions.LeaveSelf, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(List<LeaveTypeRequestModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetActiveLeaveTypes()
    {
        var result = await _mediator.Send(GetActiveLeaveTypesQuery.Create());
        return Ok(result);
    }

    [Route("{id:guid}")]
    [HttpGet]
    [HasPermission(Permissions.LeaveSelf, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(LeaveTypeRequestModel), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetLeaveType([FromRoute] Guid id)
    {
        var dto = await _mediator.Send(GetLeaveTypeQuery.Create(id));
        return Ok(dto);
    }

    [Route("{id:guid}/status")]
    [HttpPatch]
    [HasPermission(Permissions.LeaveManage)]
    [ProducesResponseType(typeof(LeaveTypeDto), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> UpdateLeaveTypeStatus([FromRoute] Guid id, [FromBody] UpdateLeaveTypeStatusRequest request)
    {
        var dto = await _mediator.Send(UpdateLeaveTypeStatusCommand.Create(id, request));
        return Ok(dto);
    }

    [Route("list")]
    [HttpPost]
    [HasPermission(Permissions.LeaveSelf, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(GetLeaveTypeListResponse), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetLeaveTypeList([FromBody] GetLeaveTypeListRequest request)
    {
        var dto = await _mediator.Send(GetLeaveTypeListQuery.Create(request));
        return Ok(dto);
    }
}
