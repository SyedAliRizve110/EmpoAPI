using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Employees.EmployeesModel;

namespace Empo.EmployeeService.Application.Employees.GetByManager;

public class GetEmployeesByManagerQuery : IQuery<List<EmployeeListModel>>
{
    public Guid ManagerId { get; }

    private GetEmployeesByManagerQuery(Guid managerId)
    {
        ManagerId = managerId;
    }

    public static GetEmployeesByManagerQuery Create(Guid managerId) => new(managerId);
}
