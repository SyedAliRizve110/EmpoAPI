using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Application.Leaves.LeaveRequest;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.ApplyLeaveRequest;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.ApproveLeaveRequest;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.CalculateLeaveDays;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.CancelLeaveRequest;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.GetLeaveRequestHistory;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.GetManagerLeaveRequests;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.GetUpcomingLeaveRequests;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.ListLeaveRequests;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.OnLeaveToday;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.RejectLeaveRequest;
using Empo.EmployeeService.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Empo.EmloyeeService.Api.Controllers;

[Route("api/leave-request")]
[ApiController]
[Authorize]
public class LeaveRequestController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeaveRequestController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("{employeeId}/apply")]
    [HttpPost]
    [HasPermission(Permissions.LeaveSelf, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(LeaveRequestDto), (int)HttpStatusCode.Created)]
    public async Task<IActionResult> ApplyLeaveRequestAsync([FromRoute] Guid employeeId, [FromBody] ApplyLeaveRequestRequest request)
    {
        var dto = await _mediator.Send(ApplyLeaveRequestCommand.Create(employeeId, request));
        return Ok(dto);
    }

    [Route("calculate-days")]
    [HttpGet]
    [HasPermission(Permissions.LeaveSelf, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(LeaveDaysCalculationModel), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> CalculateLeaveDaysAsync(
        [FromQuery] Guid employeeId,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] bool isHalfDay = false)
    {
        var result = await _mediator.Send(CalculateLeaveDaysQuery.Create(employeeId, startDate, endDate, isHalfDay));
        return Ok(result);
    }

    [Route("{employeeId}/upcoming")]
    [HttpGet]
    [HasPermission(Permissions.LeaveSelf, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(List<LeaveRequestModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetUpcomingLeaveRequestsAsync([FromRoute] Guid employeeId)
    {
        var requests = await _mediator.Send(GetUpcomingLeaveRequestsQuery.Create(employeeId));
        return Ok(requests);
    }

    [Route("{employeeId}/history")]
    [HttpGet]
    [HasPermission(Permissions.LeaveSelf, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(List<LeaveRequestModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetLeaveRequestHistoryAsync([FromRoute] Guid employeeId, [FromQuery] int? year)
    {
        var history = await _mediator.Send(GetLeaveRequestHistoryQuery.Create(employeeId, year));
        return Ok(history);
    }

    [Route("manager/{managerId}")]
    [HttpGet]
    [HasPermission(Permissions.TeamManage, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(List<LeaveRequestModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetManagerLeaveRequestsAsync([FromRoute] Guid managerId)
    {
        var requests = await _mediator.Send(GetManagerLeaveRequestsQuery.Create(managerId));
        return Ok(requests);
    }

    [Route("list")]
    [HttpPost]
    [HasPermission(Permissions.LeaveManage)]
    [ProducesResponseType(typeof(LeaveRequestListResponse), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetLeaveRequestListAsync([FromBody] LeaveRequestListRequest request)
    {
        var result = await _mediator.Send(LeaveRequestListQuery.Create(request));
        return Ok(result);
    }

    [Route("{leaveId}/approve")]
    [HttpPatch]
    [HasPermission(Permissions.TeamManage, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(LeaveRequestDto), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> ApproveLeaveRequestAsync([FromRoute] Guid leaveId)
    {
        var dto = await _mediator.Send(ApproveLeaveRequestCommand.Create(leaveId));
        return Ok(dto);
    }

    [Route("{leaveId}/reject")]
    [HttpPatch]
    [HasPermission(Permissions.TeamManage, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(LeaveRequestDto), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> RejectLeaveRequestAsync([FromRoute] Guid leaveId, [FromBody] RejectLeaveRequestRequest? request)
    {
        var dto = await _mediator.Send(RejectLeaveRequestCommand.Create(leaveId, request));
        return Ok(dto);
    }

    [Route("{leaveId}/cancel")]
    [HttpPatch]
    [HasPermission(Permissions.LeaveSelf, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(LeaveRequestDto), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> CancelLeaveRequestAsync([FromRoute] Guid leaveId)
    {
        var dto = await _mediator.Send(CancelLeaveRequestCommand.Create(leaveId));
        return Ok(dto);
    }

    [Route("on-leave-today")]
    [HttpGet]
    [ProducesResponseType(typeof(List<OnLeaveTodayModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetOnLeaveTodayAsync()
    {
        var list = await _mediator.Send(GetOnLeaveTodayQuery.Create());
        return Ok(list);
    }
}
