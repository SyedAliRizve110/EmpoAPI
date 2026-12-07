using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Application.Attendence;
using Empo.EmployeeService.Application.Attendence.ActiveEmployeesList;
using Empo.EmployeeService.Application.Attendence.AttendenceList;
using Empo.EmployeeService.Application.Attendence.ClockIn;
using Empo.EmployeeService.Application.Attendence.ClockOut;
using Empo.EmployeeService.Application.Attendence.GetAttendanceSummary;
using Empo.EmployeeService.Application.Attendence.GetTeamAttendance;
using Empo.EmployeeService.Application.Attendence.GetTodayAttendance;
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
    [HasPermission(Permissions.AttendenceClockIn)]
    [ProducesResponseType(typeof(EmployeeDto), (int)HttpStatusCode.Created)]
    public async Task<IActionResult> ClockIn([FromBody] ClockInRequest request)
    {
        var dto = await _mediator.Send(ClockInCommand.Create(request));
        return Ok();
    }

    [Route("clockOut")]
    [HttpPost]
    [HasPermission(Permissions.AttendenceClockOut)]
    [ProducesResponseType(typeof(EmployeeDto), (int)HttpStatusCode.Created)]
    public async Task<IActionResult> ClockOut([FromBody] ClockOutRequest request)
    {
        var dto = await _mediator.Send(ClockOutCommand.Create(request));
        return Ok();
    }

    [Route("{employeeId:guid}/today")]
    [HttpGet]
    [HasPermission(Permissions.AttendenceClockIn)]
    [ProducesResponseType(typeof(List<EmployeeAttendanceModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetTodayAttendanceAsync([FromRoute] Guid employeeId)
    {
        var session = await _mediator.Send(GetTodayAttendanceQuery.Create(employeeId));
        return Ok(session);
    }

    [Route("list")]
    [HttpPost]
    [HasPermission(Permissions.AttendenceList)]
    [ProducesResponseType(typeof(AttendanceListResponse), (int)HttpStatusCode.OK)]

    public async Task<IActionResult> GetAttendanceListAsync([FromBody] AttendanceListRequest request)
    {
        var attendanceList = await _mediator.Send(AttendanceListQuery.Create(request));
        return Ok(attendanceList);
    }


    [Route("active-employee")]
    [HttpPost]
    [HasPermission(Permissions.AttendenceActive)]
    [ProducesResponseType(typeof(ActiveEmployeeListResponse), (int)HttpStatusCode.OK)]

    public async Task<IActionResult> ActiveEmployeeListAsync([FromBody] ActiveEmployeeListRequest request)
    {
        var activeEmployees = await _mediator.Send(ActiveEmployeeListQuery.Create(request));
        return Ok(activeEmployees);
    }

    [Route("{employeeId:guid}/summary")]
    [HttpGet]
    [ProducesResponseType(typeof(AttendanceSummaryModel), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetSummaryAsync([FromRoute] Guid employeeId, [FromQuery] int? year, [FromQuery] int? month)
    {
        var hasPerm = User.Claims.Any(c => c.Type == "permission"
            && (c.Value == Permissions.AttendenceList || c.Value == Permissions.AttendenceClockIn));
        if (!hasPerm)
            return Forbid();

        var summary = await _mediator.Send(GetAttendanceSummaryQuery.Create(employeeId, year, month));
        return Ok(summary);
    }

    [Route("team/{managerId:guid}")]
    [HttpGet]
    [ProducesResponseType(typeof(List<TeamAttendanceMemberModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetTeamAttendanceAsync([FromRoute] Guid managerId, [FromQuery] DateOnly? date)
    {
        var hasPerm = User.Claims.Any(c => c.Type == "permission"
            && (c.Value == Permissions.LeaveRequestManager || c.Value == Permissions.AttendenceList));
        if (!hasPerm)
            return Forbid();

        var team = await _mediator.Send(GetTeamAttendanceQuery.Create(managerId, date));
        return Ok(team);
    }
}
