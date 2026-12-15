using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Infrastructure;
using Empo.EmployeeService.Infrastructure.Data.Entities.User;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Empo.EmloyeeService.Api;

public static class ServiceExtensions
{
    public static void InitializeDataBase(this IApplicationBuilder app)
    {
        using (var scope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<EmployeeContext>();
            context.Database.Migrate();
            SeedAdminPermissions(context);
        }
    }

    private static void SeedAdminPermissions(EmployeeContext context)
    {
        var allPermissions = typeof(Permissions)
            .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
            .Select(f => f.GetRawConstantValue() as string)
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => p!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (allPermissions.Count == 0)
            return;

        var existingPermissions = context.Permission
            .AsNoTracking()
            .ToDictionary(p => p.Name, p => p.Id, StringComparer.OrdinalIgnoreCase);

        var newPermissions = new List<PermissionEntity>();
        foreach (var permission in allPermissions)
        {
            if (!existingPermissions.ContainsKey(permission))
            {
                var id = Guid.NewGuid();
                newPermissions.Add(new PermissionEntity
                {
                    Id = id,
                    Name = permission,
                    Description = $"{permission.Split('.')[0]} Permission",
                    IsActive = true
                });
                existingPermissions[permission] = id;
            }
        }

        if (newPermissions.Count > 0)
        {
            context.Permission.AddRange(newPermissions);
            context.SaveChanges();
        }

        if (!context.Role.IgnoreQueryFilters().Any(r => r.Id == Constants.AdminRoleId))
            return;

        var existingAdminPermissionIds = context.Role_Permission
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(rp => rp.RoleId == Constants.AdminRoleId)
            .Select(rp => rp.PermissionId)
            .ToHashSet();

        var newAdminMappings = new List<Role_PermissionEntity>();
        foreach (var permission in allPermissions)
        {
            var permissionId = existingPermissions[permission];
            if (!existingAdminPermissionIds.Contains(permissionId))
            {
                newAdminMappings.Add(new Role_PermissionEntity
                {
                    Id = Guid.NewGuid(),
                    TenantId = Constants.DefaultTenantId,
                    RoleId = Constants.AdminRoleId,
                    PermissionId = permissionId
                });
            }
        }

        if (newAdminMappings.Count > 0)
        {
            context.Role_Permission.AddRange(newAdminMappings);
            context.SaveChanges();
        }
    }
}
