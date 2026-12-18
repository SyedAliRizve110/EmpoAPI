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

    private static IReadOnlyDictionary<string, string> GetDefinedPermissions()
    {
        var names = typeof(Permissions)
            .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
            .Select(f => f.GetRawConstantValue() as string)
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => p!)
            .Distinct(StringComparer.OrdinalIgnoreCase);

        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in names)
        {
            result[name] = Permissions.Descriptions.TryGetValue(name, out var description)
                ? description
                : $"{name.Split('.')[0]} Permission";
        }
        return result;
    }
}
