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

    public static void SeedAdminPermissions(
        EmployeeContext context,
        IReadOnlyDictionary<string, string> definedPermissions)
    {
        if (definedPermissions.Count == 0)
            return;

        var definedPermissionIds = SyncGlobalPermissions(context, definedPermissions);
        SyncAdminRolePermissions(context, definedPermissionIds);
    }

    private static List<Guid> SyncGlobalPermissions(
        EmployeeContext context,
        IReadOnlyDictionary<string, string> definedPermissions)
    {
        var existing = context.Permission.ToList();
        var definedNames = new HashSet<string>(definedPermissions.Keys, StringComparer.OrdinalIgnoreCase);

        var removedAny = RemoveUnusedPermissions(context, existing, definedNames);
        var (permissionIds, savedAny) = SavePermissions(context, existing, definedNames, definedPermissions);

        if (removedAny || savedAny)
            context.SaveChanges();

        return permissionIds;
    }

    private static (List<Guid> PermissionIds, bool HasChanges) SavePermissions(
        EmployeeContext context,
        IReadOnlyCollection<PermissionEntity> existing,
        IReadOnlySet<string> definedNames,
        IReadOnlyDictionary<string, string> definedPermissions)
    {
        var existingByName = existing
            .Where(p => definedNames.Contains(p.Name))
            .ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);

        var hasChanges = false;
        var permissionIds = new List<Guid>(definedPermissions.Count);

        foreach (var (name, description) in definedPermissions)
        {
            if (existingByName.TryGetValue(name, out var entity))
            {
                if (!string.Equals(entity.Description, description, StringComparison.Ordinal) || !entity.IsActive)
                {
                    entity.Description = description;
                    entity.IsActive = true;
                    hasChanges = true;
                }
                permissionIds.Add(entity.Id);
                continue;
            }

            var id = Guid.NewGuid();
            context.Permission.Add(new PermissionEntity
            {
                Id = id,
                Name = name,
                Description = description,
                IsActive = true
            });
            permissionIds.Add(id);
            hasChanges = true;
        }

        return (permissionIds, hasChanges);
    }

    private static bool RemoveUnusedPermissions(
        EmployeeContext context,
        IReadOnlyCollection<PermissionEntity> existing,
        IReadOnlySet<string> definedNames)
    {
        var obsolete = existing.Where(p => !definedNames.Contains(p.Name)).ToList();
        if (obsolete.Count == 0)
            return false;

        var obsoleteIds = obsolete.Select(p => p.Id).ToList();
        var obsoleteMappings = context.Role_Permission
            .IgnoreQueryFilters()
            .Where(rp => obsoleteIds.Contains(rp.PermissionId))
            .ToList();

        if (obsoleteMappings.Count > 0)
            context.Role_Permission.RemoveRange(obsoleteMappings);

        context.Permission.RemoveRange(obsolete);
        return true;
    }

    private static void SyncAdminRolePermissions(EmployeeContext context, IReadOnlyCollection<Guid> permissionIds)
    {
        var adminRoles = context.Role
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.Name == "Admin"
                || context.User.IgnoreQueryFilters().Any(u => u.IsTenantOwner && u.RoleId == r.Id))
            .Select(r => new AdminRoleTarget(r.Id, r.TenantId))
            .ToList();

        if (adminRoles.Count == 0)
            return;

        var newMappings = BuildMissingAdminMappings(context, adminRoles, permissionIds);
        if (newMappings.Count == 0)
            return;

        context.Role_Permission.AddRange(newMappings);
        context.SaveChanges();
    }

    private static List<Role_PermissionEntity> BuildMissingAdminMappings(
        EmployeeContext context,
        IReadOnlyCollection<AdminRoleTarget> adminRoles,
        IReadOnlyCollection<Guid> permissionIds)
    {
        var adminRoleIds = adminRoles.Select(r => r.Id).ToList();
        var existingMappings = context.Role_Permission
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(rp => adminRoleIds.Contains(rp.RoleId))
            .Select(rp => new { rp.RoleId, rp.PermissionId })
            .ToHashSet();

        return (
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
    }

    private readonly record struct AdminRoleTarget(Guid Id, Guid TenantId);
}
