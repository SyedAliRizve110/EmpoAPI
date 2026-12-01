using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Employees.ServiceInterface;
using Empo.EmployeeService.Application.Leaves.LeaveType;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveBalance.AddLeaveBalance;

public class AddLeaveBalanceCommandHandler : ICommandHandler<AddLeaveBalanceCommand, bool>
{
    private readonly ILeaveBalanceService _service;
    private readonly IEmployeeService _empService;

    public AddLeaveBalanceCommandHandler(ILeaveBalanceService service, IEmployeeService empService)
    {
        _service = service;
        _empService = empService;
    }

    public async Task<bool> Handle(AddLeaveBalanceCommand _request, CancellationToken cancellationToken)
    {
        var request = _request.Request;
        if (request.EmployeeId == Guid.Empty)
        {
            throw new BadRequestException("EmployeeId is required.");
        }
        var employeeExists = await _empService.IsEmployeeExist(request.EmployeeId);
        if (!employeeExists)
        {
            throw new NotFoundException("Employee", request.EmployeeId);
        }
        if (request.LeaveBalances.Count() == 0)
        {
            throw new BadRequestException("No Leave type found");
        }

        // Validate duplicate LeaveTypeId inside the request itself
        var duplicateLeaveTypes = request.LeaveBalances
            .GroupBy(x => new { x.LeaveTypeId })
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateLeaveTypes.Any())
        {
            throw new BadRequestException("Duplicate leave types found in the request.");
        }

        // Validate leave type already exist for the employee and year
        var leaveTypeIds = request.LeaveBalances.Select(lb => lb.LeaveTypeId).ToList();
        if(await _service.IsLeaveBalanceTypeExist(request.EmployeeId, request.Year, leaveTypeIds))
        {
            throw new BadRequestException("Leave balance already exists of this type for the given employee and year.");
        }
        var leave = await _service.AddLeaveBalance(request);
        return leave;
    }
}
