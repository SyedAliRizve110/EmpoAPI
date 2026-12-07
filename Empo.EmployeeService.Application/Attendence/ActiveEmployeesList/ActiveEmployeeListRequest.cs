using Empo.BuildingBlocks.Application.SharedModels;

namespace Empo.EmployeeService.Application.Attendence.ActiveEmployeesList;

public class ActiveEmployeeListRequest : ModelFilterBase
{
    public string? search { get; set; }
    public DateOnly? Date { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? BranchId { get; set; }
    public bool IncludeUnclosedPriorDays { get; set; } = false;
}
