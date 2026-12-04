using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.LeaveBalance.ListLeaveBalance;

public class LeaveBalanceListQueryHandler : IQueryHandler<LeaveBalanceListQuery, LeaveBalanceListResponse>
{
    private readonly ILeaveBalanceService _service;

    public LeaveBalanceListQueryHandler(ILeaveBalanceService service)
    {
        _service = service;
    }

    public async Task<LeaveBalanceListResponse> Handle(LeaveBalanceListQuery query, CancellationToken cancellationToken)
    {
        return await _service.ListAsync(query.Request);
    }
}
