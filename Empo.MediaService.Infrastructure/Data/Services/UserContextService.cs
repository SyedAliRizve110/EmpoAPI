using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Empo.MediaService.Infrastructure.Data.Services;

public class UserContextService : IUserContextService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserContextService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
    public Guid? GetUserId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext?.User?.Identity?.IsAuthenticated != true)
            return null;

        var userId = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userId, out var id))
            return null;
        return id;
    }
    public string GetEmail()
    {
        var email = _httpContextAccessor.HttpContext?
    .User
    .FindFirst(ClaimTypes.Email)?.Value;
        if (string.IsNullOrEmpty(email))
            return null;
        return email;
    }

    public Guid? GetEmployeeId()
    {
        var employeeId = _httpContextAccessor.HttpContext?
            .User
            .FindFirst("EmployeeId")?.Value; // null-safe: returns null if claim absent
        if (!Guid.TryParse(employeeId, out var id))
            return null;

        return id;
    }

    public Guid? GetTenantId()
    {
        var tenantId = _httpContextAccessor.HttpContext?
            .User?
            .FindFirst("TenantId")?.Value;
        if (!Guid.TryParse(tenantId, out var id))
            return null;
        return id;
    }

    public string? GetRole()
    {
        return _httpContextAccessor.HttpContext?.User?
            .FindFirst(ClaimTypes.Role)?.Value;
    }

    public string? GetCompanyName()
    {
        return _httpContextAccessor.HttpContext?.User?
            .FindFirst("CompanyName")?.Value;
    }

    public bool HasPermission(string permission)
    {
        return _httpContextAccessor.HttpContext?.User?
            .Claims.Any(c => c.Type == "permission" && c.Value == permission) == true;
    }
}
