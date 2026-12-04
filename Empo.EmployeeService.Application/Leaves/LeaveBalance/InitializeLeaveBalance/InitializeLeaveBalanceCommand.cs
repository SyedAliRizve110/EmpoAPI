using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.LeaveBalance.InitializeLeaveBalance;

public class InitializeLeaveBalanceCommand : CommandBase<InitializeLeaveBalanceResponse>
{
    public InitializeLeaveBalanceRequest Request { get; set; } = new();

    public static InitializeLeaveBalanceCommand Create(InitializeLeaveBalanceRequest request)
    {
        return new InitializeLeaveBalanceCommand
        {
            Request = request
        };
    }
}
