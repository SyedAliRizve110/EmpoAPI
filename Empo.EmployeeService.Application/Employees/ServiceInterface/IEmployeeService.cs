using Empo.EmployeeService.Application.Employees.Celebrations;
using Empo.EmployeeService.Application.Employees.CreateEmployee;
using Empo.EmployeeService.Application.Employees.EmployeesModel;
using Empo.EmployeeService.Application.Employees.GetEmployeeList;
using Empo.EmployeeService.Application.Employees.UserSummaries;

namespace Empo.EmployeeService.Application.Employees.ServiceInterface;

public interface IEmployeeService
{
    Task<Guid> AddEmployee(CreateEmployeeRequestModel request);
    Task<bool> IsEmployeeEmailExistsAsync(string email);
    Task<Guid> UpdateEmployee(EmployeeModel request);
    Task<EmployeeListModel> GetEmployeeDetails(Guid employeeId);
    Task<GetEmployeeListResponse> EmployeeListAsync(GetEmployeeListRequest request);
    Task<bool> IsEmployeeExist(Guid employeeId);
    Task<List<UserSummaryModel>> GetUserSummariesAsync(List<Guid> userIds);
    Task UpdateStatusAsync(Guid employeeId, bool isActive);
    Task<List<EmployeeListModel>> GetByManagerIdAsync(Guid managerId);
    Task<List<CelebrationModel>> GetCelebrationsAsync(int days);
}
