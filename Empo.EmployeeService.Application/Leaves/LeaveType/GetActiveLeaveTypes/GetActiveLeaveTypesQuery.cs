using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.LeaveType.GetActiveLeaveTypes;

public class GetActiveLeaveTypesQuery : IQuery<List<LeaveTypeRequestModel>>
{
    public static GetActiveLeaveTypesQuery Create()
    {
        return new GetActiveLeaveTypesQuery();
    }
}
