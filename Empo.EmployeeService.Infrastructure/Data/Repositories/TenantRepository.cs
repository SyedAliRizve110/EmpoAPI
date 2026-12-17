using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.EmployeeService.Application.AuthService;
using Empo.EmployeeService.Application.Employees.EmployeesModel;
using Empo.EmployeeService.Application.Enums;
using Empo.EmployeeService.Application.Tenant.Models;
using Empo.EmployeeService.Application.Tenant.ServiceInterface;
using Empo.EmployeeService.Application.Tenant.UpdateCurrentTenant;
using Empo.EmployeeService.Infrastructure.Data.Entities.Employee;
using Empo.EmployeeService.Infrastructure.Data.Entities.Tenant;
using Empo.EmployeeService.Infrastructure.Data.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Infrastructure.Data.Repositories;

public class TenantRepository : ITenantService
{
    private readonly EmployeeContext _dbContext;

    private static readonly string[] DefaultEmployeePermissions =
    {
        "Employee.Get", "Employee.Update", "Employee.List",
        "Attendence.ClockIn", "Attendence.ClockOut", "Attendence.List",
        "LeaveType.Get", "LeaveBalance.Get",
        "Branch.List", "Branch.Get", "Branch.Employee-List",
        "Department.Get", "Department.List", "Department.Employee-List",
        "Designation.Get", "Designation.List", "Designation.Employee-List",
        "LeaveRequest.Apply", "LeaveRequest.Get", "LeaveRequest.History", "LeaveRequest.Cancel",
        "Holiday.List",
        "EmployeeBank.Create", "EmployeeBank.Update", "EmployeeBank.Get",
        "WorkHistory.Get",
        "EmployeeEducation.Create", "EmployeeEducation.Update", "EmployeeEducation.Get",
        MediaPermissions.PostCreate, MediaPermissions.PostView, MediaPermissions.PostLike,
        MediaPermissions.PostComment, MediaPermissions.PostDelete,
        MediaPermissions.EmployeeDocumentUpload, MediaPermissions.EmployeeDocumentGet,
        MediaPermissions.ProfilePictureUpload
    };

    public TenantRepository(EmployeeContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> IsSlugExistsAsync(string slug, CancellationToken cancellationToken = default)
    {
        return _dbContext.Tenant
            .IgnoreQueryFilters()
            .AsNoTracking()
            .AnyAsync(t => t.Slug == slug, cancellationToken);
    }

    public Task<bool> IsEmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        return _dbContext.User
            .IgnoreQueryFilters()
            .AsNoTracking()
            .AnyAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);
    }

    public Task<EmailVerificationOtpModel?> GetLatestActiveOtpByEmailAsync(
        string normalizedEmail,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.EmailVerificationOtp
            .AsNoTracking()
            .Where(o => o.Email.ToLower() == normalizedEmail && !o.IsUsed)
            .OrderByDescending(o => o.DateCreated)
            .Select(o => new EmailVerificationOtpModel(
                o.Id,
                o.Email,
                o.OtpHash,
                o.ExpiresAt,
                o.AttemptCount,
                o.IsUsed,
                o.DateCreated))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task SaveRegistrationOtpAsync(
        string normalizedEmail,
        string otpHash,
        DateTime expiresAt,
        CancellationToken cancellationToken = default)
    {
        var previousOtps = await _dbContext.EmailVerificationOtp
            .Where(o => o.Email.ToLower() == normalizedEmail && !o.IsUsed)
            .ToListAsync(cancellationToken);

        previousOtps.ForEach(o => o.IsUsed = true);

        await _dbContext.EmailVerificationOtp.AddAsync(new EmailVerificationOtpEntity
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            OtpHash = otpHash,
            ExpiresAt = expiresAt,
            AttemptCount = 0,
            IsUsed = false
        }, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task IncrementOtpAttemptAsync(Guid otpId, int maxAttempts, CancellationToken cancellationToken = default)
    {
        var otpRecord = await _dbContext.EmailVerificationOtp
            .FirstOrDefaultAsync(o => o.Id == otpId, cancellationToken);

        if (otpRecord == null)
            return;

        otpRecord.AttemptCount += 1;
        if (otpRecord.AttemptCount >= maxAttempts)
            otpRecord.IsUsed = true;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<TenantWorkspaceCreatedResult> CreateTenantWorkspaceAsync(
        CreateTenantWorkspaceModel workspace,
        CancellationToken cancellationToken = default)
    {
        var activePermissions = await _dbContext.Permission
            .AsNoTracking()
            .Where(p => p.IsActive)
            .ToListAsync(cancellationToken);

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var otpRecord = await _dbContext.EmailVerificationOtp
            .FirstOrDefaultAsync(o => o.Id == workspace.OtpId, cancellationToken);
        if (otpRecord != null)
            otpRecord.IsUsed = true;

        var tenant = new TenantEntity
        {
            Id = Guid.NewGuid(),
            Name = workspace.CompanyName,
            Slug = workspace.Slug,
            Industry = workspace.Industry,
            TimeZoneId = workspace.TimeZoneId,
            IsSetupCompleted = false,
            IsActive = true
        };
        await _dbContext.Tenant.AddAsync(tenant, cancellationToken);

        var adminRole = new RoleEntity
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Name = "Admin",
            Description = "Full workspace access",
            IsActive = true
        };
        var employeeRole = new RoleEntity
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Name = "Employee",
            Description = "Self-service access",
            IsActive = true
        };
        await _dbContext.Role.AddRangeAsync(new[] { adminRole, employeeRole }, cancellationToken);

        var rolePermissions = BuildRolePermissions(tenant.Id, adminRole.Id, employeeRole.Id, activePermissions);
        await _dbContext.Role_Permission.AddRangeAsync(rolePermissions, cancellationToken);

        var employee = new EmployeeEntity
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            FirstName = workspace.AdminFirstName,
            LastName = workspace.AdminLastName,
            Email = workspace.Email,
            IsActive = true,
            EmployeeRole = EmployeeRoleEnum.Admin,
            AddressId = null
        };
        await _dbContext.Employee.AddAsync(employee, cancellationToken);

        if (!string.IsNullOrWhiteSpace(workspace.Phone))
        {
            await _dbContext.Phone.AddAsync(new EmployeePhoneEntity
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                EmployeeId = employee.Id,
                CountryCode = string.Empty,
                Number = workspace.Phone
            }, cancellationToken);
        }

        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            EmployeeId = employee.Id,
            RoleId = adminRole.Id,
            UserName = workspace.Email,
            Email = workspace.Email,
            EmailConfirmed = true,
            PhoneNumber = workspace.Phone,
            PhoneNumberConfirmed = !string.IsNullOrWhiteSpace(workspace.Phone),
            PasswordHash = workspace.PasswordHash,
            IsActive = true,
            IsTenantOwner = true,
            LastLoginAt = DateTime.UtcNow
        };
        await _dbContext.User.AddAsync(user, cancellationToken);

        await _dbContext.RefreshToken.AddAsync(new RefreshTokenEntity
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            UserId = user.Id,
            Token = workspace.RefreshToken,
            ExpiresAt = workspace.RefreshTokenExpiresAt
        }, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new TenantWorkspaceCreatedResult
        {
            User = BuildUserModel(tenant, adminRole, employee, user),
            Permissions = activePermissions.Select(p => p.Name).ToList()
        };
    }

    public async Task<TenantModel?> GetTenantByIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        var tenant = await _dbContext.Tenant
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == tenantId, cancellationToken);

        return tenant == null ? null : MapTenant(tenant);
    }

    public async Task<TenantModel?> UpdateTenantAsync(
        Guid tenantId,
        UpdateTenantRequest request,
        CancellationToken cancellationToken = default)
    {
        var tenant = await _dbContext.Tenant
            .FirstOrDefaultAsync(t => t.Id == tenantId, cancellationToken);

        if (tenant == null)
            return null;

        tenant.Name = request.Name.Trim();
        tenant.Industry = string.IsNullOrWhiteSpace(request.Industry) ? null : request.Industry.Trim();
        tenant.TimeZoneId = string.IsNullOrWhiteSpace(request.TimeZoneId) ? tenant.TimeZoneId : request.TimeZoneId.Trim();
        tenant.IsSetupCompleted = request.IsSetupCompleted;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapTenant(tenant);
    }

    private static List<Role_PermissionEntity> BuildRolePermissions(
        Guid tenantId,
        Guid adminRoleId,
        Guid employeeRoleId,
        List<PermissionEntity> activePermissions)
    {
        var permMap = activePermissions.ToDictionary(p => p.Name, p => p.Id, StringComparer.OrdinalIgnoreCase);

        var rolePermissions = activePermissions
            .Select(p => new Role_PermissionEntity
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                RoleId = adminRoleId,
                PermissionId = p.Id
            })
            .ToList();

        foreach (var name in DefaultEmployeePermissions.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!permMap.TryGetValue(name, out var permissionId))
                continue;

            rolePermissions.Add(new Role_PermissionEntity
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                RoleId = employeeRoleId,
                PermissionId = permissionId
            });
        }

        return rolePermissions;
    }

    private static UserModel BuildUserModel(
        TenantEntity tenant,
        RoleEntity adminRole,
        EmployeeEntity employee,
        UserEntity user)
    {
        return new UserModel
        {
            Id = user.Id,
            TenantId = tenant.Id,
            CompanyName = tenant.Name,
            IsSetupCompleted = tenant.IsSetupCompleted,
            EmployeeId = employee.Id,
            UserName = user.UserName,
            Email = user.Email,
            IsActive = true,
            RoleId = adminRole.Id,
            Role = new RoleModel { Id = adminRole.Id, Name = adminRole.Name },
            Employee = new EmployeeModel
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email
            }
        };
    }

    private static TenantModel MapTenant(TenantEntity tenant) => new()
    {
        Id = tenant.Id,
        Name = tenant.Name,
        Slug = tenant.Slug,
        Industry = tenant.Industry,
        TimeZoneId = tenant.TimeZoneId,
        IsSetupCompleted = tenant.IsSetupCompleted,
        IsActive = tenant.IsActive,
        DateCreated = tenant.DateCreated
    };
}
