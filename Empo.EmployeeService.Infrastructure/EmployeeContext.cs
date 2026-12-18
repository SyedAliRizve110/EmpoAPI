using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.EmployeeService.Infrastructure.Data;
using Empo.EmployeeService.Infrastructure.Data.Entities.Branch;
using Empo.EmployeeService.Infrastructure.Data.Entities.CommonEntity;
using Empo.EmployeeService.Infrastructure.Data.Entities.Department;
using Empo.EmployeeService.Infrastructure.Data.Entities.Designation;
using Empo.EmployeeService.Infrastructure.Data.Entities.Education;
using Empo.EmployeeService.Infrastructure.Data.Entities.Employee;
using Empo.EmployeeService.Infrastructure.Data.Entities.Leave;
using Empo.EmployeeService.Infrastructure.Data.Entities.Tenant;
using Empo.EmployeeService.Infrastructure.Data.Entities.User;
using Empo.EmployeeService.Infrastructure.Data.Entities.WorkHistory;
using Empo.EmployeeService.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Diagnostics;
using System.Reflection;

namespace Empo.EmployeeService.Infrastructure;

public class EmployeeContext : DbContext
{
    private readonly IUserContextService _userInfoProvider;
    #region Employee

    public DbSet<EmployeeEntity> Employee { get; set; }
    public DbSet<EmployeePhoneEntity> Phone { get; set; }
    public DbSet<EmployeeAttendanceEntity> Attendence { get; set; }
    public DbSet<AttendanceRegularizationEntity> AttendanceRegularization { get; set; }
    public DbSet<AddressEntity> Address { get; set; }
    public DbSet<DepartmentEntity> Department { get; set; }
    public DbSet<DesignationEntity> Designation { get; set; }
    public DbSet<BranchEntity> Branch { get; set; }
    public DbSet<EmployeeBankEntity> EmployeeBank { get; set; }
    public DbSet<EmployeeEducationEntity> Education { get; set; }
    public DbSet<EmployeeWorkHistoryEntity> WorkHistory { get; set; }

    #endregion

    #region User

    public DbSet<TenantEntity> Tenant { get; set; }
    public DbSet<UserEntity> User { get; set; }
    public DbSet<RefreshTokenEntity> RefreshToken { get; set; }
    public DbSet<PasswordResetOtpEntity> PasswordResetOtp { get; set; }
    public DbSet<EmailVerificationOtpEntity> EmailVerificationOtp { get; set; }

    //Role and Permission
    public DbSet<RoleEntity> Role { get; set; }
    public DbSet<PermissionEntity> Permission { get; set; }
    public DbSet<Role_PermissionEntity> Role_Permission { get; set; }
    // public DbSet<User_RoleEntity> User_Role { get; set; }

    #endregion


    #region Leave
    public DbSet<LeaveTypeEntity> LeaveType { get; set; }
    public DbSet<EmployeeLeaveBalanceEntity> EmployeeLeaveBalance { get; set; }
    public DbSet<LeaveRequestEntity> LeaveRequest { get; set; }
    public DbSet<HolidayEntity> Holiday { get; set; }
    #endregion

    private Guid? CurrentTenantId => _userInfoProvider.GetTenantId();

    public EmployeeContext(DbContextOptions<EmployeeContext> options, IUserContextService userInfoProvider)
    : base(options)
    {
        _userInfoProvider = userInfoProvider;
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(SchemaNames.Application);

        modelBuilder.Entity<TenantEntity>()
            .HasIndex(t => t.Slug)
            .IsUnique();

        modelBuilder.Entity<UserEntity>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<EmailVerificationOtpEntity>()
            .HasIndex(o => o.Email);

        modelBuilder.Entity<AttendanceRegularizationEntity>(entity =>
        {
            entity.HasOne(r => r.Employee)
                .WithMany()
                .HasForeignKey(r => r.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(r => r.Attendance)
                .WithMany()
                .HasForeignKey(r => r.AttendanceId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(r => new { r.TenantId, r.EmployeeId, r.Date });
        });

        ApplyTenantFilter(modelBuilder);
        modelBuilder.SeedDataBase();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        SetChangesInternal();
        var result = await base.SaveChangesAsync(cancellationToken);
        return result;
    }

    public override int SaveChanges()
    {
        SetChangesInternal();
        var result = base.SaveChanges();
        return result;
    }

    private void SetChangesInternal()
    {
        var listEntriesTenantEntityBase = ChangeTracker.Entries<TenantEntityBase>().ToList();
        if (listEntriesTenantEntityBase.Count > 0)
        {
            SetTenantEntityBase(listEntriesTenantEntityBase);
        }

        var listEntriesEntityBase = ChangeTracker.Entries<EntityBase>().ToList();
        if (listEntriesEntityBase.Count > 0)
        {
            SetEntityBase(listEntriesEntityBase);
        }
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.LogTo(message => Debug.WriteLine(message));

    public void SetTenantEntityBase(List<EntityEntry<TenantEntityBase>> list)
    {
        var tenantId = _userInfoProvider.GetTenantId();
        foreach (var entry in list)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.TenantId == Guid.Empty && tenantId.HasValue)
                    {
                        entry.Entity.SetTenantId(tenantId.Value);
                    }
                    break;
                case EntityState.Modified:
                    entry.Property(nameof(TenantEntityBase.TenantId)).IsModified = false;
                    break;
            }
        }
    }
    public void ApplyTenantFilter(ModelBuilder modelBuilder)
    {
        var setGlobalQueryMethod = typeof(EmployeeContext)
            .GetMethod(nameof(SetGlobalQuery), BindingFlags.Public | BindingFlags.Instance)!;

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(TenantEntityBase).IsAssignableFrom(entityType.ClrType) && !entityType.ClrType.IsAbstract)
            {
                var method = setGlobalQueryMethod.MakeGenericMethod(entityType.ClrType);
                method.Invoke(this, new object[] { modelBuilder });
            }
        }
    }
    public void SetEntityBase(List<EntityEntry<EntityBase>> list)
    {
        var userId = _userInfoProvider.GetUserId();
        foreach (var entry in list)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.SetDataRecorderMetadata(userId, true);
                    break;
                case EntityState.Modified:
                    entry.Property("DateCreated").IsModified = false;
                    entry.Property("CreatedBy").IsModified = false;
                    entry.Entity.SetDataRecorderMetadata(userId, false);
                    break;
            }
        }
    }

    public void SetGlobalQuery<T>(ModelBuilder builder) where T : TenantEntityBase
    {
        builder.Entity<T>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    }
}

