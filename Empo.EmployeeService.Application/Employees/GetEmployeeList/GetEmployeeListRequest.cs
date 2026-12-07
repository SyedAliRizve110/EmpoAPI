using Empo.BuildingBlocks.Application.SharedModels;

namespace Empo.EmployeeService.Application.Employees.GetEmployeeList;

public class GetEmployeeListRequest : ModelFilterBase
{
    public string? search { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? DesignationId { get; set; }
    public bool? IsActive { get; set; }
}
