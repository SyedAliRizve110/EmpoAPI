using AutoMapper;
using Empo.EmployeeService.Application.Attendence;
using Empo.EmployeeService.Application.AuthService;
using Empo.EmployeeService.Application.AuthService.Permission.CreatePermission;
using Empo.EmployeeService.Application.AuthService.Permission.PermissionList;
using Empo.EmployeeService.Application.AuthService.Role.CreateRole;
using Empo.EmployeeService.Application.AuthService.Role.GetRoleDetails;
using Empo.EmployeeService.Application.AuthService.Role.RoleList;
using Empo.EmployeeService.Application.AuthService.Role.UpdateRole;
using Empo.EmployeeService.Application.Branch;
using Empo.EmployeeService.Application.Branch.CreateBranch;
using Empo.EmployeeService.Application.CommonRequestModel;
using Empo.EmployeeService.Application.Department;
using Empo.EmployeeService.Application.Department.CreateDepartment;
using Empo.EmployeeService.Application.Department.GetDepartmentDetails;
using Empo.EmployeeService.Application.Department.UpdateDepartment;
using Empo.EmployeeService.Application.Designations;
using Empo.EmployeeService.Application.Designations.CreateDesignation;
using Empo.EmployeeService.Application.Designations.UpdateDesignation;
using Empo.EmployeeService.Application.EmployeeBank;
using Empo.EmployeeService.Application.EmployeeBank.Create;
using Empo.EmployeeService.Application.EmployeeEducation;
using Empo.EmployeeService.Application.EmployeeEducation.CreateEmployeeEducation;
using Empo.EmployeeService.Application.Employees.CreateEmployee;
using Empo.EmployeeService.Application.Employees.EmployeesModel;
using Empo.EmployeeService.Application.EmployeeWorkHistory;
using Empo.EmployeeService.Application.EmployeeWorkHistory.CreateEmployeeWorkHistory;
using Empo.EmployeeService.Application.EmployeeWorkHistory.UpdateEmployeeWorkHistory;
using Empo.EmployeeService.Application.Leaves.Holiday;
using Empo.EmployeeService.Application.Leaves.Holiday.CreateHoliday;
using Empo.EmployeeService.Application.Leaves.Holiday.UpdateHoliday;
using Empo.EmployeeService.Application.Leaves.LeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveRequest;
using Empo.EmployeeService.Application.Leaves.LeaveRequest.ApplyLeaveRequest;
using Empo.EmployeeService.Application.Leaves.LeaveType;
using Empo.EmployeeService.Infrastructure.Data.Entities.Branch;
using Empo.EmployeeService.Infrastructure.Data.Entities.CommonEntity;
using Empo.EmployeeService.Infrastructure.Data.Entities.Department;
using Empo.EmployeeService.Infrastructure.Data.Entities.Designation;
using Empo.EmployeeService.Infrastructure.Data.Entities.Education;
using Empo.EmployeeService.Infrastructure.Data.Entities.Employee;
using Empo.EmployeeService.Infrastructure.Data.Entities.Leave;
using Empo.EmployeeService.Infrastructure.Data.Entities.User;
using Empo.EmployeeService.Infrastructure.Data.Entities.WorkHistory;

namespace Empo.EmployeeService.Infrastructure.Data.Mappers;

public class EmployeeMapper : Profile
{
    public EmployeeMapper()
    {
        #region Employee
        CreateMap<EmployeeModel, EmployeeEntity>().ReverseMap();
        CreateMap<EmployeePhoneModel, EmployeePhoneEntity>().ReverseMap();
        CreateMap<EmployeeAttendanceModel, EmployeeAttendanceEntity>().ReverseMap();
        CreateMap<AddressModel, AddressEntity>().ReverseMap();

        CreateMap<CreateEmployeeRequestModel, EmployeeEntity>().ReverseMap();
        CreateMap<CreateEmployeeAddressModel, AddressEntity>().ReverseMap();
        CreateMap<CreateEmployeePhoneModel, EmployeePhoneEntity>().ReverseMap();

        // employee bank
        CreateMap<CreateEmployeeBankRequest, EmployeeBankEntity>().ReverseMap();
        CreateMap<EmployeeBankModel, EmployeeBankEntity>().ReverseMap();


        #endregion

        #region Department
        CreateMap<DepartmentModel, DepartmentEntity>().ReverseMap();
        CreateMap<CreateDepartmentRequest, DepartmentEntity>().ReverseMap();
        CreateMap<GetDepartmentDetailsResponse, DepartmentEntity>().ReverseMap();
        CreateMap<UpdateDepartmentRequestModel, DepartmentEntity>().ReverseMap();

        #endregion

        #region Designation
        CreateMap<DesignationEntity, DesignationModel>().ReverseMap();
        CreateMap<CreateDesignationRequest, DesignationEntity>().ReverseMap();
        CreateMap<UpdateDesignationRequest, DesignationEntity>().ReverseMap();

        #endregion

        #region Branch
        CreateMap<BranchEntity, BranchModel>().ReverseMap();
        CreateMap<CreateBranchRequest, BranchEntity>().ReverseMap();
        CreateMap<CreateBranchAddressModel, AddressEntity>().ReverseMap();

        #endregion

        #region User
        CreateMap<RefreshTokenEntity, RefreshTokenModel>().ReverseMap();
        CreateMap<UserEntity, UserModel>()
            .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Tenant != null ? src.Tenant.Name : string.Empty))
            .ForMember(dest => dest.IsSetupCompleted, opt => opt.MapFrom(src => src.Tenant != null ? src.Tenant.IsSetupCompleted : true))
            .ReverseMap()
            .ForMember(dest => dest.Tenant, opt => opt.Ignore());
        #endregion

        #region Role
        CreateMap<RoleEntity, RoleModel>().ReverseMap();
        CreateMap<Role_PermissionEntity, Role_PermissionModel>().ReverseMap();
        CreateMap<Role_PermissionEntity, Role_PermissionModel>().ReverseMap();
        CreateMap<GetRoleDetailResponse, RoleEntity>().ReverseMap();
        CreateMap<CreateRoleRequest, RoleEntity>().ReverseMap();
        CreateMap<UpdateRoleRequest, RoleEntity>().ReverseMap();
        CreateMap<RoleResponseModel, RoleEntity>().ReverseMap();
        #endregion

        #region Permission
        CreateMap<CreatePermissionRequest, PermissionEntity>().ReverseMap();
        CreateMap<PermissionEntity, PermissionResponseModel>().ReverseMap();
        CreateMap<PermissionEntity, PermissionModel>().ReverseMap();
        #endregion

        #region WorkHistory
        CreateMap<CreateEmployeeWorkHistoryModel, EmployeeWorkHistoryEntity>().ReverseMap();
        CreateMap<EmployeeWorkHistoryModel, EmployeeWorkHistoryEntity>().ReverseMap();
        CreateMap<UpdateEmployeeWorkHistoryRequest, EmployeeWorkHistoryEntity>().ReverseMap();
        #endregion

        #region Education
        CreateMap<CreateEmployeeEducationModel, EmployeeEducationEntity>().ReverseMap();
        CreateMap<EmployeeEducationModel, EmployeeEducationEntity>().ReverseMap();
        #endregion

        #region Leave

        #region Holiday
        CreateMap<HolidayEntity, HolidayModel>().ReverseMap();
        CreateMap<CreateHolidayItemRequest, HolidayEntity>().ReverseMap();
        CreateMap<UpdateHolidayRequest, HolidayEntity>().ReverseMap();
        #endregion

        #region LeaveType
        CreateMap<LeaveTypeEntity, LeaveTypeRequestModel>().ReverseMap();
        CreateMap<CreateLeaveTypeRequest, LeaveTypeEntity>().ReverseMap();
        #endregion

        #region LeaveBalance
        CreateMap<EmployeeLeaveBalanceEntity, LeaveBalanceModel>()
            .ForMember(dest => dest.LeaveTypeName, opt => opt.MapFrom(src => src.LeaveType != null ? src.LeaveType.Name : string.Empty))
            .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee != null ? (src.Employee.FirstName + " " + src.Employee.LastName).Trim() : string.Empty))
            .ReverseMap();
        #endregion

        #region LeaveRequest
        CreateMap<LeaveRequestEntity, LeaveRequestModel>()
            .ForMember(dest => dest.LeaveTypeName, opt => opt.MapFrom(src => src.LeaveType != null ? src.LeaveType.Name : string.Empty))
            .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee != null ? (src.Employee.FirstName + " " + src.Employee.LastName).Trim() : string.Empty))
            .ForMember(dest => dest.EmployeeEmail, opt => opt.MapFrom(src => src.Employee != null ? src.Employee.Email : string.Empty))
            .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Employee != null && src.Employee.Department != null ? src.Employee.Department.Name : null))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Employee != null && src.Employee.Branch != null ? src.Employee.Branch.Name : null))
            .ReverseMap();
        CreateMap<ApplyLeaveRequestRequest, LeaveRequestEntity>().ReverseMap();
        #endregion

        #endregion
    }
}