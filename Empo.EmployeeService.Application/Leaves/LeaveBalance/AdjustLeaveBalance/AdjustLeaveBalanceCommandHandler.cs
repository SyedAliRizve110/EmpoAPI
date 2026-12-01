using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Employees.ServiceInterface;
using Empo.EmployeeService.Application.Leaves.LeaveType;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveBalance.AdjustLeaveBalance;

public class AdjustLeaveBalanceCommandHandler : ICommandHandler<AdjustLeaveBalanceCommand, LeaveBalanceDto>
{
    private readonly ILeaveBalanceService _service;
    private readonly IEmployeeService _empService;
    private readonly ILeaveTypeService _leaveTypeService;

    public AdjustLeaveBalanceCommandHandler(
        ILeaveBalanceService service,
        IEmployeeService empService,
        ILeaveTypeService leaveTypeService)
    {
        _service = service;
        _empService = empService;
        _leaveTypeService = leaveTypeService;
    }

    public async Task<LeaveBalanceDto> Handle(AdjustLeaveBalanceCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        if (request.EmployeeId == Guid.Empty)
        {
            throw new BadRequestException("EmployeeId is required.");
        }

        if (request.LeaveTypeId == Guid.Empty)
        {
            throw new BadRequestException("LeaveTypeId is required.");
        }

        var employeeExists = await _empService.IsEmployeeExist(request.EmployeeId);
        if (!employeeExists)
        {
            throw new NotFoundException("Employee", request.EmployeeId);
        }

        var leaveType = await _leaveTypeService.GetAsyncById(request.LeaveTypeId);
        if (leaveType == null)
        {
            throw new NotFoundException("LeaveType", request.LeaveTypeId);
        }

        int targetYear = request.Year > 0 ? request.Year : DateTime.UtcNow.Year;

        var balances = await _service.GetByEmployeeIdAsync(request.EmployeeId, targetYear);
        var existingBalance = balances.FirstOrDefault(b => b.LeaveTypeId == request.LeaveTypeId);

        if (existingBalance == null)
        {
            throw new NotFoundException("Leave balance does not exist for this employee, leave type, and year.");
        }

        if (request.Id.HasValue && request.Id.Value != Guid.Empty && existingBalance.Id != request.Id.Value)
        {
            throw new NotFoundException("EmployeeLeaveBalance", request.Id.Value);
        }

        if (request.TotalAllocated < 0)
        {
            throw new BadRequestException("TotalAllocated cannot be negative.");
        }

        if (!request.TotalAllocated.HasValue &&
            request.AdjustmentDays.HasValue &&
            (existingBalance.TotalAllocated + request.AdjustmentDays.Value) < 0)
        {
            throw new BadRequestException("TotalAllocated cannot be negative after adjustment.");
        }

        if (request.Used < 0)
        {
            throw new BadRequestException("Used days cannot be negative.");
        }

        return await _service.AdjustAsync(command.Request);
    }
}
