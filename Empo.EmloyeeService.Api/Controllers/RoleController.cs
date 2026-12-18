using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Application.AuthService.Role.AssignRolePermission;
using Empo.EmployeeService.Application.AuthService.Role.AssignUserRole;
using Empo.EmployeeService.Application.AuthService.Role.CreateRole;
using Empo.EmployeeService.Application.AuthService.Role.GetRoleDetails;
using Empo.EmployeeService.Application.AuthService.Role.RevokePermission;
using Empo.EmployeeService.Application.AuthService.Role.RoleList;
using Empo.EmployeeService.Application.AuthService.Role.RoleStatus;
using Empo.EmployeeService.Application.AuthService.Role.SyncRolePermissions;
using Empo.EmployeeService.Application.AuthService.Role.UpdateRole;
using Empo.EmployeeService.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Empo.EmloyeeService.Api.Controllers
{
    [Route("api/role")]
    [ApiController]
    [Authorize]
    public class RoleController : Controller
    {
        private readonly IMediator _mediator;
        public RoleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Route("")]
        [HttpPost]
        [HasPermission(Permissions.RoleManage)]
        [ProducesResponseType(typeof(RoleDto), (int)HttpStatusCode.Created)]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest request)
        {
            var dto = await _mediator.Send(CreateRoleCommand.Create(request));
            return Ok(dto);
        }

        [Route("")]
        [HttpPut]
        [HasPermission(Permissions.RoleManage)]
        [ProducesResponseType(typeof(RoleDto), (int)HttpStatusCode.Created)]
        public async Task<IActionResult> UpdateRole([FromBody] UpdateRoleRequest request)
        {
            var dto = await _mediator.Send(UpdateRoleCommand.Update(request));
            return Ok(dto);
        }

        [Route("{roleId}")]
        [HttpGet]
        [HasPermission(Permissions.RoleManage)]
        [ProducesResponseType(typeof(GetRoleDetailResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetRoleDetailsAsync([FromRoute] Guid roleId)
        {
            var roleDetails = await _mediator.Send(GetRoleDetailsQuery.Get(roleId));
            return Ok(roleDetails);
        }

        [Route("list")]
        [HttpPost]
        [HasPermission(Permissions.RoleManage, Permissions.UserManage, Permissions.EmployeeManage)]
        [ProducesResponseType(typeof(RoleListResponse), (int)HttpStatusCode.OK)]

        public async Task<IActionResult> GetRoleListAsync([FromBody] RoleListRequest request)
        {
            var roleList = await _mediator.Send(RoleListQuery.Get(request));
            return Ok(roleList);
        }

        [Route("status")]
        [HttpPost]
        [HasPermission(Permissions.RoleManage)]
        [ProducesResponseType(typeof(RoleDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> UpdateStatus(RoleStatusRequest request)
        {
            var dto = await _mediator.Send(RoleStatusCommand.Create(request));
            return Ok(dto);
        }

        [Route("assign-permission")]
        [HttpPost]
        [HasPermission(Permissions.RoleManage)]
        [ProducesResponseType(typeof(RoleDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AssignPermission(AssignRolePermissionRequest request)
        {
            var dto = await _mediator.Send(AssignRolePermisssionCommand.Update(request));
            return Ok(dto);
        }

        [Route("{roleId:guid}/permissions")]
        [HttpPut]
        [HasPermission(Permissions.RoleManage)]
        [ProducesResponseType(typeof(RoleDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SyncPermissionsAsync([FromRoute] Guid roleId, [FromBody] SyncRolePermissionsRequest request)
        {
            var dto = await _mediator.Send(SyncRolePermissionsCommand.Create(roleId, request));
            return Ok(dto);
        }

        [Route("revoke-permission")]
        [HttpPost]
        [HasPermission(Permissions.RoleManage)]
        [ProducesResponseType(typeof(RoleDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RevokePermission(RevokePermissionRequest request)
        {
            var dto = await _mediator.Send(RevokePermissionCommand.Update(request));
            return Ok(dto);
        }

        [Route("assign-user")]
        [HttpPost]
        [HasPermission(Permissions.UserManage)]
        [ProducesResponseType(typeof(RoleDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AssignRoleToUser(AssignUserRoleRequest request)
        {
            var dto = await _mediator.Send(AssignUserRoleCommand.Update(request));
            return Ok(dto);
        }
    }
}
