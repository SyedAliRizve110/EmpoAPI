using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.LeaveBalance.ListLeaveBalance;

public class LeaveBalanceListQuery : IQuery<LeaveBalanceListResponse>
{
    public LeaveBalanceListRequest Request { get; private set; } = new();

    public static LeaveBalanceListQuery Create(LeaveBalanceListRequest request)
    {
        return new LeaveBalanceListQuery
        {
            Request = request
        };
    }
}
