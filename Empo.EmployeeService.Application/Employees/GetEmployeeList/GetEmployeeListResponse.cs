using Empo.EmployeeService.Application.Employees.EmployeesModel;

namespace Empo.EmployeeService.Application.Employees.GetEmployeeList;

public class GetEmployeeListResponse
{
    public IEnumerable<EmployeeListModel> Collection { get; set; }
    public long TotalRecords { get; set; }
}
