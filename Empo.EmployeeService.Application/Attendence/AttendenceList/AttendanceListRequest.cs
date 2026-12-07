using Empo.BuildingBlocks.Application.SharedModels;
using Empo.EmployeeService.Application.Enums;

namespace Empo.EmployeeService.Application.Attendence.AttendenceList;

public class AttendanceListRequest : ModelFilterBase
{
    public Guid? employeeId { get; set; } = null;
    public DateOnly? Date { get; set; } = null;
    public DateOnly? FromDate { get; set; } = null;
    public DateOnly? ToDate { get; set; } = null;
    public AttendanceSessionStatus? Status { get; set; } = null;
    public Guid? DepartmentId { get; set; } = null;
    public Guid? BranchId { get; set; } = null;
}
