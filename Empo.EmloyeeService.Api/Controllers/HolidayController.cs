using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Application.Leaves.Holiday.CreateHoliday;
using Empo.EmployeeService.Application.Leaves.Holiday.DeleteHoliday;
using Empo.EmployeeService.Application.Leaves.Holiday.InitializeHolidays;
using Empo.EmployeeService.Application.Leaves.Holiday.ListHoliday;
using Empo.EmployeeService.Application.Leaves.Holiday.UpdateHoliday;
using Empo.EmployeeService.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Empo.EmloyeeService.Api.Controllers;

[Route("api/holiday")]
[ApiController]
[Authorize]
public class HolidayController : ControllerBase
{
    private readonly IMediator _mediator;

    public HolidayController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("")]
    [HttpPost]
    [HasPermission(Permissions.HolidayManage)]
    [ProducesResponseType(typeof(List<HolidayDto>), (int)HttpStatusCode.Created)]
    public async Task<IActionResult> CreateHolidaysAsync([FromBody] CreateHolidayRequest request)
    {
        var result = await _mediator.Send(CreateHolidayCommand.Create(request));
        return Ok(result);
    }

    [Route("")]
    [HttpPut]
    [HasPermission(Permissions.HolidayManage)]
    [ProducesResponseType(typeof(HolidayDto), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> UpdateHolidayAsync([FromBody] UpdateHolidayRequest request)
    {
        var result = await _mediator.Send(UpdateHolidayCommand.Create(request));
        return Ok(result);
    }

    [Route("{id:guid}")]
    [HttpDelete]
    [HasPermission(Permissions.HolidayManage)]
    [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> DeleteHolidayAsync([FromRoute] Guid id)
    {
        var result = await _mediator.Send(DeleteHolidayCommand.Create(id));
        return Ok(result);
    }

    [Route("list")]
    [HttpPost]
    [HasPermission(Permissions.HolidayView, Permissions.HolidayManage)]
    [ProducesResponseType(typeof(HolidayListResponse), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetHolidayListAsync([FromBody] HolidayListRequest request)
    {
        var result = await _mediator.Send(HolidayListQuery.Create(request));
        return Ok(result);
    }
    [Route("initialize")]
    [HttpPost]
    [HasPermission(Permissions.HolidayManage)]
    [ProducesResponseType(typeof(InitializeHolidaysResponse), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> InitializeHolidaysAsync([FromBody] InitializeHolidaysRequest? request)
    {
        var result = await _mediator.Send(InitializeHolidaysCommand.Create(request));
        return Ok(result);
    }
}
