using Empo.EmployeeService.Infrastructure.Data.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Infrastructure.Data;

public static class DataSeeder
{
    public static void SeedDataBase(this ModelBuilder modelBuilder)
    {
        // Multi-tenant workspace: companies, roles, and admin accounts are created
        // dynamically via POST /api/tenant/register.
    }

    public static void SeedAdminPermissions(EmployeeContext context, IReadOnlyCollection<string> definedPermissions)
    {
        if (definedPermissions.Count == 0)
            return;

        var definedPermissionIds = SyncGlobalPermissions(context, definedPermissions);
        SyncAdminRolePermissions(context, definedPermissionIds);
    }

    private static List<Guid> SyncGlobalPermissions(EmployeeContext context, IReadOnlyCollection<string> definedPermissions)
    {
        var existingByName = context.Permission
            .AsNoTracking()
            .ToDictionary(p => p.Name, p => p.Id, StringComparer.OrdinalIgnoreCase);

        var newPermissions = new List<PermissionEntity>();
        foreach (var permission in definedPermissions)
        {
            if (existingByName.ContainsKey(permission))
                continue;

            var id = Guid.NewGuid();
            newPermissions.Add(new PermissionEntity
            {
                Id = id,
                Name = permission,
                Description = $"{permission.Split('.')[0]} Permission",
                IsActive = true
            });
            existingByName[permission] = id;
        }

        if (newPermissions.Count > 0)
        {
            context.Permission.AddRange(newPermissions);
            context.SaveChanges();
        }

        return definedPermissions.Select(p => existingByName[p]).ToList();
    }

    private static void SyncAdminRolePermissions(EmployeeContext context, IReadOnlyCollection<Guid> permissionIds)
    {
        var adminRoles = context.Role
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.Name == "Admin")
            .Select(r => new { r.Id, r.TenantId })
            .ToList();

        if (adminRoles.Count == 0)
            return;

        var adminRoleIds = adminRoles.Select(r => r.Id).ToList();
        var existingMappings = context.Role_Permission
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(rp => adminRoleIds.Contains(rp.RoleId))
            .Select(rp => new { rp.RoleId, rp.PermissionId })
            .ToHashSet();

        var newMappings = (
            from adminRole in adminRoles
            from permissionId in permissionIds
            where !existingMappings.Contains(new { RoleId = adminRole.Id, PermissionId = permissionId })
            select new Role_PermissionEntity
            {
                Id = Guid.NewGuid(),
                TenantId = adminRole.TenantId,
                RoleId = adminRole.Id,
                PermissionId = permissionId
            }).ToList();

        if (newMappings.Count == 0)
            return;

        context.Role_Permission.AddRange(newMappings);
        context.SaveChanges();
    }
}
