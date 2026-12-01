using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.LeaveBalance.AddLeaveBalance;

public class AddLeaveBalanceCommand : CommandBase<bool>
{
    public AddLeaveBalanceRequest Request { get; set; }

    public static AddLeaveBalanceCommand Create(AddLeaveBalanceRequest request)
    {
        return new AddLeaveBalanceCommand
        {
            Request = request
        };
    }
}
