using Empo.EmloyeeService.Api.Authorization;
using Empo.EmployeeService.Infrastructure;
using Empo.EmployeeService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Empo.EmloyeeService.Api;

public static class ServiceExtensions
{
    public static void InitializeDataBase(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<EmployeeContext>();

        context.Database.Migrate();
        DataSeeder.SeedAdminPermissions(context, GetDefinedPermissions());
    }

    private static List<string> GetDefinedPermissions()
    {
        return typeof(Permissions)
            .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
            .Select(f => f.GetRawConstantValue() as string)
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => p!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
