namespace Empo.EmployeeService.Application.Employees.EmployeesModel;

public class EmployeeListModel : EmployeeModel
{
    public Guid? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public Guid? BranchId { get; set; }
    public string? BranchName { get; set; }
    public Guid? DesignationId { get; set; }
    public string? DesignationName { get; set; }
}
