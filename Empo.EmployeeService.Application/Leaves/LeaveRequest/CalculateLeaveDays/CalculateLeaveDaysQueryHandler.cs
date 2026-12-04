using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.CalculateLeaveDays;

public class CalculateLeaveDaysQueryHandler : IQueryHandler<CalculateLeaveDaysQuery, LeaveDaysCalculationModel>
{
    private readonly ILeaveRequestService _service;
    private readonly IEmployeeService _empService;

    public CalculateLeaveDaysQueryHandler(ILeaveRequestService service, IEmployeeService empService)
    {
        _service = service;
        _empService = empService;
    }

    public async Task<LeaveDaysCalculationModel> Handle(CalculateLeaveDaysQuery query, CancellationToken cancellationToken)
    {
        if (query.EmployeeId == Guid.Empty)
        {
            throw new BadRequestException("EmployeeId is required.");
        }

        if (!await _empService.IsEmployeeExist(query.EmployeeId))
        {
            throw new NotFoundException("Employee", query.EmployeeId);
        }

        if (query.StartDate.Date > query.EndDate.Date)
        {
            throw new BadRequestException("StartDate cannot be after EndDate.");
        }

        if (query.IsHalfDay && query.StartDate.Date != query.EndDate.Date)
        {
            throw new BadRequestException("Half-day leave can only be applied for a single day.");
        }

        return await _service.CalculateWorkingDaysAsync(query.EmployeeId, query.StartDate, query.EndDate, query.IsHalfDay);
    }
}
