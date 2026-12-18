using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Application.Employees.Celebrations;
using Empo.EmployeeService.Application.Employees.CreateEmployee;
using Empo.EmployeeService.Application.Employees.EmployeesModel;
using Empo.EmployeeService.Application.Employees.GetByManager;
using Empo.EmployeeService.Application.Employees.GetEmployeeDetails;
using Empo.EmployeeService.Application.Employees.GetEmployeeList;
using Empo.EmployeeService.Application.Employees.UpdateEmployee;
using Empo.EmployeeService.Application.Employees.UpdateStatus;
using Empo.EmployeeService.Application.Employees.UserSummaries;
using Empo.EmployeeService.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Empo.EmloyeeService.Api.Controllers;

[Route("api/employee")]
[ApiController]
[Authorize] //must be logged in (valid JWT) for every action below
public class EmployeeController : Controller
{
    private readonly IMediator _mediator;


    public EmployeeController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("")]
    [HttpPost]
    [HasPermission(Permissions.EmployeeManage)] //any autheticated user with Employee.Manage (eg. admin/HR)
    [ProducesResponseType(typeof(EmployeeDto), (int)HttpStatusCode.Created)]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeRequestModel request)
    {
        var dto = await _mediator.Send(CreateEmployeeCommand.Create(request));
        return Ok(dto);
    }

    [Route("")]
    [HttpPut]
    [HasPermission(Permissions.EmployeeSelf, Permissions.EmployeeManage)] //self or HR/admin
    [ProducesResponseType(typeof(EmployeeDto), (int)HttpStatusCode.Created)]
    public async Task<IActionResult> UpdateEmployee([FromBody] EmployeeModel request)
    {
        var dto = await _mediator.Send(UpdateEmployeeCommand.Create(request));
        return Ok(dto);
    }

    [Route("{employeeId}")]
    [HttpGet]
    [HasPermission(Permissions.EmployeeSelf, Permissions.EmployeeManage)] //self or HR/admin
    [ProducesResponseType(typeof(EmployeeListModel), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetEmployeeDetailsAsync([FromRoute] Guid employeeId)
    {
        var vendorDetails = await _mediator.Send(GetEmployeeDetailsQuery.Create(employeeId));
        return Ok(vendorDetails);
    }

    [Route("list")]
    [HttpPost]
    [HasPermission(Permissions.EmployeeDirectory, Permissions.EmployeeManage)] //anyone with Employee.List
    [ProducesResponseType(typeof(GetEmployeeListResponse), (int)HttpStatusCode.OK)]

    public async Task<IActionResult> GetEmployeeListAsync([FromBody] GetEmployeeListRequest request)
    {
        var employeeList = await _mediator.Send(GetEmployeeListQuery.Create(request));
        return Ok(employeeList);
    }

    [Route("user-summaries")]
    [HttpPost]
    [ProducesResponseType(typeof(List<UserSummaryModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetUserSummariesAsync([FromBody] GetUserSummariesRequest request)
    {
        var summaries = await _mediator.Send(GetUserSummariesQuery.Create(request?.UserIds));
        return Ok(summaries);
    }

    [Route("{employeeId:guid}/status")]
    [HttpPatch]
    [HasPermission(Permissions.EmployeeManage)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> UpdateEmployeeStatusAsync([FromRoute] Guid employeeId, [FromBody] UpdateEmployeeStatusRequest request)
    {
        await _mediator.Send(UpdateEmployeeStatusCommand.Create(employeeId, request));
        return NoContent();
    }

    [Route("manager/{managerId:guid}")]
    [HttpGet]
    [HasPermission(Permissions.EmployeeDirectory, Permissions.EmployeeManage)]
    [ProducesResponseType(typeof(List<EmployeeListModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetEmployeesByManagerAsync([FromRoute] Guid managerId)
    {
        var list = await _mediator.Send(GetEmployeesByManagerQuery.Create(managerId));
        return Ok(list);
    }

    [Route("celebrations")]
    [HttpGet]
    [ProducesResponseType(typeof(List<CelebrationModel>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetCelebrationsAsync([FromQuery] int? days)
    {
        var list = await _mediator.Send(GetCelebrationsQuery.Create(days));
        return Ok(list);
    }
}
