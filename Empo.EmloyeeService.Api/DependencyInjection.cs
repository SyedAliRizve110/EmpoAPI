using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmloyeeService.Api.BackgroundJobs;
using Empo.EmployeeService.Api.Jwt;
using Empo.EmployeeService.Application.Attendence.ServiceInterface;
using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Application.Branch.ServiceInterface;
using Empo.EmployeeService.Application.Department.ServiceInterface;
using Empo.EmployeeService.Application.Designations.ServiceInterface;
using Empo.EmployeeService.Application.EmployeeBank;
using Empo.EmployeeService.Application.EmployeeEducation;
using Empo.EmployeeService.Application.Employees.ServiceInterface;
using Empo.EmployeeService.Application.EmployeeWorkHistory;
using Empo.EmployeeService.Application.Interface;
using Empo.EmployeeService.Application.Leaves.Holiday;
using Empo.EmployeeService.Application.Leaves.LeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveRequest;
using Empo.EmployeeService.Application.Leaves.LeaveType;
using Empo.EmployeeService.Application.Notification;
using Empo.EmployeeService.Application.Tenant.ServiceInterface;
using Empo.EmployeeService.Infrastructure.Data.EmailTemplate;
using Empo.EmployeeService.Infrastructure.Data.Entities.User;
using Empo.EmployeeService.Infrastructure.Data.Repositories;
using Empo.EmployeeService.Infrastructure.Data.Repositories.AuthRepository;
using Empo.EmployeeService.Infrastructure.Data.Repositories.LeaveRepository;
using Empo.EmployeeService.Infrastructure.Data.Services;
using Microsoft.AspNetCore.Identity;

namespace Empo.EmloyeeService.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration
        ) => services.AddEmployeeModule(configuration);

    public static IServiceCollection AddEmployeeModule(
        this IServiceCollection services,
        IConfiguration configuration
        )
    {
        // Permission Authorization from BuildingBlocks
        services.AddPermissionAuthorization();

        // services
        services.AddScoped<PasswordHasher<UserEntity>>();
        services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IUserContextService, UserContextService>();
        services.AddScoped<IEmailTemplateService, EmailTemplateService>();
        services.AddHttpClient<INotificationService, NotificationService>();

        // repo
        services.AddScoped<IEmployeeService, EmployeeRepository>();
        services.AddScoped<IPasswordResetOtpService, PasswordResetOtpRepository>();
        services.AddScoped<IAttendanceService, AttendanceRepository>();
        services.AddScoped<IRegularizationService, RegularizationRepository>();
        services.AddScoped<IDepartmentService, DepartmentRepository>();
        services.AddScoped<IDesignationService, DesignationRepository>();
        services.AddScoped<IBranchService, BranchRepository>();
        services.AddScoped<IUserService, UserRepository>();
        services.AddScoped<IPermissionService, PermissionRepository>();
        services.AddScoped<IRoleService, RoleRepository>();
        services.AddScoped<IEmployeeBankService, EmployeeBankRepository>();
        services.AddScoped<IEmployeeWorkHistoryService, EmployeeWorkHistoryRepository>();
        services.AddScoped<IEmployeeEducationService, EmployeeEducationRepository>();
        services.AddScoped<ILeaveTypeService, LeaveTypeRepository>();
        services.AddScoped<ILeaveBalanceService, LeaveBalanceRepository>();
        services.AddScoped<ILeaveRequestService, LeaveRequestRepository>();
        services.AddScoped<IHolidayService, HolidayRepository>();
        services.AddScoped<ITenantService, TenantRepository>();

        // background jobs
        services.AddScoped<IAutoClockOutJobService, AutoClockOutJobService>();
        services.AddHostedService<NightlyAttendanceCleanupWorker>();
        return services;
    }
}
