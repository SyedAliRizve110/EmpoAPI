using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Employees.ServiceInterface;
using Empo.EmployeeService.Application.Leaves.LeaveType;
using Empo.EmployeeService.Application.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.ApplyLeaveRequest;

public class ApplyLeaveRequestCommandHandler : ICommandHandler<ApplyLeaveRequestCommand, LeaveRequestDto>
{
    private readonly ILeaveRequestService _service;
    private readonly IEmployeeService _empService;
    private readonly ILeaveTypeService _leaveTypeService;
    public ApplyLeaveRequestCommandHandler(ILeaveRequestService service, IEmployeeService empService, ILeaveTypeService leaveTypeService)
    {
        _service = service;
        _empService = empService;
        _leaveTypeService = leaveTypeService;
    }

    public async Task<LeaveRequestDto> Handle(ApplyLeaveRequestCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        if (command.EmployeeId == Guid.Empty)
        {
            throw new BadRequestException("EmployeeId is required.");
        }

        if (request.LeaveTypeId == Guid.Empty)
        {
            throw new BadRequestException("LeaveTypeId is required.");
        }

        var employeeExists = await _empService.IsEmployeeExist(command.EmployeeId);
        if (!employeeExists)
        {
            throw new NotFoundException("Employee", command.EmployeeId);
        }

        var leaveType = await _leaveTypeService.GetAsyncById(request.LeaveTypeId);
        if (leaveType == null) 
        {
            throw new NotFoundException("LeaveType", request.LeaveTypeId);
        }

        if (request.StartDate.Date > request.EndDate.Date)
        {
            throw new BadRequestException("StartDate cannot be after EndDate.");
        }
        decimal numberOfDays = request.NumberOfDays ?? (decimal)((request.EndDate.Date - request.StartDate.Date).TotalDays + 1);
        if (numberOfDays <= 0)
        {
            throw new BadRequestException("NumberOfDays must be greater than zero.");
        }
        return await _service.ApplyAsync(command.Request, command.EmployeeId);
    }
}
