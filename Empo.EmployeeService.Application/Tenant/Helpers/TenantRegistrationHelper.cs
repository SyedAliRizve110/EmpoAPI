using System.Text.RegularExpressions;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Tenant.ServiceInterface;

namespace Empo.EmployeeService.Application.Tenant.Helpers;

internal static class TenantRegistrationHelper
{
    internal static string NormalizeAndValidateSlug(string? requestedSlug, string companyName)
    {
        var raw = string.IsNullOrWhiteSpace(requestedSlug) ? companyName : requestedSlug;
        var lower = raw.Trim().ToLowerInvariant();
        var slug = Regex.Replace(lower, @"[^a-z0-9]+", "-").Trim('-');
        slug = slug.Length > 100 ? slug[..100].Trim('-') : slug;

        if (string.IsNullOrWhiteSpace(slug))
            throw new BadRequestException("A valid workspace slug is required.");

        return slug;
    }

    internal static async Task EnsureSlugAndEmailAvailableAsync(
        ITenantService tenantService,
        string slug,
        string normalizedEmail,
        string rawEmail,
        CancellationToken cancellationToken)
    {
        if (await tenantService.IsSlugExistsAsync(slug, cancellationToken))
            throw new AlreadyExistsException("Company", "Slug", slug);

        if (await tenantService.IsEmailExistsAsync(normalizedEmail, cancellationToken))
            throw new AlreadyExistsException("User", "Email", rawEmail);
    }
}
