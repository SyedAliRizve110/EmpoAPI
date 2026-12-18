using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Attendence.Regularization.Models;

namespace Empo.EmployeeService.Application.Attendence.Regularization.GetPendingRegularizations;

public class GetPendingRegularizationsQuery : QueryBase<List<AttendanceRegularizationModel>>
{
    public static GetPendingRegularizationsQuery Create() => new();
}
