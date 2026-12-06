using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Employees.ServiceInterface;
using Empo.EmployeeService.Application.Leaves.LeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveType;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.ApplyLeaveRequest;

public class ApplyLeaveRequestCommandHandler : ICommandHandler<ApplyLeaveRequestCommand, LeaveRequestDto>
{
    private readonly ILeaveRequestService _service;
    private readonly IEmployeeService _empService;
    private readonly ILeaveTypeService _leaveTypeService;
    private readonly ILeaveBalanceService _leaveBalanceService;
    private readonly IUserContextService _userContext;

    public ApplyLeaveRequestCommandHandler(
        ILeaveRequestService service,
        IEmployeeService empService,
        ILeaveTypeService leaveTypeService,
        ILeaveBalanceService leaveBalanceService,
        IUserContextService userContext)
    {
        _service = service;
        _empService = empService;
        _leaveTypeService = leaveTypeService;
        _leaveBalanceService = leaveBalanceService;
        _userContext = userContext;
    }

    public async Task<LeaveRequestDto> Handle(ApplyLeaveRequestCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        if (command.EmployeeId == Guid.Empty)
        {
            throw new BadRequestException("EmployeeId is required.");
        }

        OwnershipGuard.EnsureSelfOrPermission(_userContext, command.EmployeeId, EmployeePermissions.LeaveRequestManageAny);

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

        if (!leaveType.IsActive)
        {
            throw new BadRequestException("Selected leave type is inactive.");
        }

        if (request.StartDate.Date > request.EndDate.Date)
        {
            throw new BadRequestException("StartDate cannot be after EndDate.");
        }

        if (request.StartDate.Year != request.EndDate.Year)
        {
            throw new BadRequestException("Leave requests cannot span across calendar years. Please submit separate requests for each year.");
        }

        if (request.IsHalfDay && request.StartDate.Date != request.EndDate.Date)
        {
            throw new BadRequestException("Half-day leave can only be applied for a single day.");
        }

        var calculation = await _service.CalculateWorkingDaysAsync(command.EmployeeId, request.StartDate, request.EndDate, request.IsHalfDay);
        decimal numberOfDays = calculation.WorkingDays;
        if (numberOfDays <= 0)
        {
            throw new BadRequestException("Selected date range contains no working days (only weekends or holidays).");
        }

        var hasOverlap = await _service.HasOverlappingLeaveRequestAsync(command.EmployeeId, request.StartDate, request.EndDate);
        if (hasOverlap)
        {
            throw new ConflictException("An overlapping pending or approved leave request already exists for the selected dates.");
        }

        var balances = await _leaveBalanceService.GetByEmployeeIdAsync(command.EmployeeId, request.StartDate.Year);
        var balance = balances.FirstOrDefault(b => b.LeaveTypeId == request.LeaveTypeId);

        if (balance == null)
        {
            if (leaveType.IsPaid)
            {
                throw new BadRequestException($"No leave balance allocated for '{leaveType.Name}' in year {request.StartDate.Year}.");
            }
        }
        else if (balance.Available < numberOfDays)
        {
            throw new BadRequestException($"Insufficient leave balance. Available: {balance.Available}, Requested: {numberOfDays}.");
        }

        return await _service.ApplyAsync(command.Request, command.EmployeeId, numberOfDays);
    }
}
