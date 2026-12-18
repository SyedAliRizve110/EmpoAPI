using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Application.Attendence;
using Empo.EmployeeService.Application.Attendence.ActiveEmployeesList;
using Empo.EmployeeService.Application.Attendence.AttendenceList;
using Empo.EmployeeService.Application.Attendence.ClockIn;
using Empo.EmployeeService.Application.Attendence.ClockOut;
using Empo.EmployeeService.Application.Attendence.GetAttendanceSummary;
using Empo.EmployeeService.Application.Attendence.GetTeamAttendance;
using Empo.EmployeeService.Application.Attendence.GetTodayAttendance;
using Empo.EmployeeService.Application.Attendence.Regularization.ApproveRegularization;
using Empo.EmployeeService.Application.Attendence.Regularization.GetPendingRegularizations;
using Empo.EmployeeService.Application.Attendence.Regularization.Models;
using Empo.EmployeeService.Application.Attendence.Regularization.RejectRegularization;
using Empo.EmployeeService.Application.Attendence.Regularization.SubmitRegularization;
using Empo.EmployeeService.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Empo.EmloyeeService.Api.Controllers;

[Route("api/attendence")]
[ApiController]
[Authorize]
public class AttendenceController : Controller
{
    private readonly IMediator _mediator;


    public AttendenceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("clockIn")]
    [HttpPost]
    [HasPermission(Permissions.AttendanceSelf, Permissions.AttendanceManage)]
    [ProducesResponseType(typeof(EmployeeDto), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> ClockIn([FromBody] ClockInRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ClockInIP))
            request.ClockInIP = ResolveClientIp();

        var dto = await _mediator.Send(ClockInCommand.Create(request));
        return Ok(dto);
    }

    [Route("clockOut")]
    [HttpPost]
    [HasPermission(Permissions.AttendanceSelf, Permissions.AttendanceManage)]
    [ProducesResponseType(typeof(EmployeeDto), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> ClockOut([FromBody] ClockOutRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ClockOutIP))
            request.ClockOutIP = ResolveClientIp();

        var dto = await _mediator.Send(ClockOutCommand.Create(request));
        return Ok(dto);
    }

    [Route("{employeeId:guid}/today")]
    [HttpGet]
    [HasPermission(Permissions.AttendanceSelf, Permissions.AttendanceManage)]
    [ProducesResponseType(typeof(List<EmployeeAttendanceModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetTodayAttendanceAsync([FromRoute] Guid employeeId)
    {
        var session = await _mediator.Send(GetTodayAttendanceQuery.Create(employeeId));
        return Ok(session);
    }

    [Route("list")]
    [HttpPost]
    [HasPermission(Permissions.AttendanceSelf, Permissions.AttendanceManage)]
    [ProducesResponseType(typeof(AttendanceListResponse), (int)HttpStatusCode.OK)]

    public async Task<IActionResult> GetAttendanceListAsync([FromBody] AttendanceListRequest request)
    {
        var attendanceList = await _mediator.Send(AttendanceListQuery.Create(request));
        return Ok(attendanceList);
    }


    [Route("active-employee")]
    [HttpPost]
    [HasPermission(Permissions.AttendanceManage)]
    [ProducesResponseType(typeof(ActiveEmployeeListResponse), (int)HttpStatusCode.OK)]

    public async Task<IActionResult> ActiveEmployeeListAsync([FromBody] ActiveEmployeeListRequest request)
    {
        var activeEmployees = await _mediator.Send(ActiveEmployeeListQuery.Create(request));
        return Ok(activeEmployees);
    }

    [Route("{employeeId:guid}/summary")]
    [HttpGet]
    [HasPermission(Permissions.AttendanceSelf, Permissions.AttendanceManage)]
    [ProducesResponseType(typeof(AttendanceSummaryModel), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetSummaryAsync([FromRoute] Guid employeeId, [FromQuery] int? year, [FromQuery] int? month)
    {
        var summary = await _mediator.Send(GetAttendanceSummaryQuery.Create(employeeId, year, month));
        return Ok(summary);
    }

    [Route("team/{managerId:guid}")]
    [HttpGet]
    [HasPermission(Permissions.TeamManage, Permissions.AttendanceManage)]
    [ProducesResponseType(typeof(List<TeamAttendanceMemberModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetTeamAttendanceAsync([FromRoute] Guid managerId, [FromQuery] DateOnly? date)
    {
        var team = await _mediator.Send(GetTeamAttendanceQuery.Create(managerId, date));
        return Ok(team);
    }

    [Route("regularize")]
    [HttpPost]
    [HasPermission(Permissions.AttendanceSelf, Permissions.AttendanceManage)]
    [ProducesResponseType(typeof(AttendanceRegularizationModel), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> SubmitRegularizationAsync([FromBody] SubmitRegularizationRequest request)
    {
        var result = await _mediator.Send(SubmitRegularizationCommand.Create(request));
        return Ok(result);
    }

    [Route("regularize/pending")]
    [HttpGet]
    [HasPermission(Permissions.TeamManage, Permissions.AttendanceManage, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(List<AttendanceRegularizationModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetPendingRegularizationsAsync()
    {
        var result = await _mediator.Send(GetPendingRegularizationsQuery.Create());
        return Ok(result);
    }

    [Route("regularize/{requestId:guid}/approve")]
    [HttpPatch]
    [HasPermission(Permissions.TeamManage, Permissions.AttendanceManage, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(AttendanceRegularizationModel), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> ApproveRegularizationAsync([FromRoute] Guid requestId)
    {
        var result = await _mediator.Send(ApproveRegularizationCommand.Create(requestId));
        return Ok(result);
    }

    [Route("regularize/{requestId:guid}/reject")]
    [HttpPatch]
    [HasPermission(Permissions.TeamManage, Permissions.AttendanceManage, Permissions.LeaveManage)]
    [ProducesResponseType(typeof(AttendanceRegularizationModel), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> RejectRegularizationAsync([FromRoute] Guid requestId, [FromBody] RejectRegularizationRequest? request)
    {
        var result = await _mediator.Send(RejectRegularizationCommand.Create(requestId, request));
        return Ok(result);
    }

    private string? ResolveClientIp()
    {
        var forwarded = Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(forwarded))
        {
            var first = forwarded.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .FirstOrDefault();
            if (TryNormalizeIp(first, out var normalizedForwarded))
                return normalizedForwarded;
        }

        var realIp = Request.Headers["X-Real-IP"].FirstOrDefault();
        if (TryNormalizeIp(realIp, out var normalizedReal))
            return normalizedReal;

        var remoteIp = HttpContext.Connection.RemoteIpAddress;
        return remoteIp is null ? null : NormalizeIpAddress(remoteIp);
    }

    private static bool TryNormalizeIp(string? raw, out string normalized)
    {
        normalized = string.Empty;
        if (string.IsNullOrWhiteSpace(raw))
            return false;

        var candidate = raw.Trim();
        // Strip ":port" when an IPv4 address includes a proxy port suffix.
        if (candidate.Count(c => c == ':') == 1)
        {
            var colonIdx = candidate.IndexOf(':');
            candidate = candidate[..colonIdx];
        }

        if (!IPAddress.TryParse(candidate, out var parsed))
            return false;

        normalized = NormalizeIpAddress(parsed);
        return true;
    }

    private static string NormalizeIpAddress(IPAddress address)
    {
        if (IPAddress.IsLoopback(address))
            return IPAddress.Loopback.ToString();

        return address.IsIPv4MappedToIPv6
            ? address.MapToIPv4().ToString()
            : address.ToString();
    }
}
