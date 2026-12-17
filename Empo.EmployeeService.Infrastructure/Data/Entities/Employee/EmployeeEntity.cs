using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.EmployeeService.Application.Enums;
using Empo.EmployeeService.Infrastructure.Data.Entities.Branch;
using Empo.EmployeeService.Infrastructure.Data.Entities.CommonEntity;
using Empo.EmployeeService.Infrastructure.Data.Entities.Department;
using Empo.EmployeeService.Infrastructure.Data.Entities.Designation;
using Empo.EmployeeService.Infrastructure.Data.Entities.Education;
using Empo.EmployeeService.Infrastructure.Data.Entities.Leave;
using Empo.EmployeeService.Infrastructure.Data.Entities.WorkHistory;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Empo.EmployeeService.Infrastructure.Data.Entities.Employee;

public class EmployeeEntity : TenantEntityBase
{
    [MaxLength(100)]
    public string FirstName { get; set; }

    [MaxLength(100)]
    public string LastName { get; set; }

    [MaxLength(200)]
    public string Email { get; set; }

    public DateOnly DateOfBirth { get; set; }
    public bool IsActive { get; set; }
    public EmployeeRoleEnum EmployeeRole { get; set; }
    public Guid? AddressId { get; set; }
    [ForeignKey(nameof(AddressId))]
    public AddressEntity? Address { get; set; }

    public ICollection<EmployeeAttendanceEntity>? Attendance { get; set; }
    public EmployeePhoneEntity Phone { get; set; }

    [ForeignKey(nameof(DepartmentId))]
    public Guid? DepartmentId { get; set; }
    public DepartmentEntity? Department { get; set; }

    [ForeignKey(nameof(DesignationId))]
    public Guid? DesignationId { get; set; }
    public DesignationEntity? Designation { get; set; }

    [ForeignKey(nameof(BranchId))]
    public Guid? BranchId { get; set; }
    public BranchEntity? Branch { get; set; }

    //navigation
    public EmployeeBankEntity EmployeeBank { get; set; }
    public ICollection<EmployeeWorkHistoryEntity>? WorkHistory { get; set; }
    public ICollection<EmployeeEducationEntity>? Education { get; set; }
    public ICollection<EmployeeLeaveBalanceEntity> LeaveBalance { get; set; }
}
