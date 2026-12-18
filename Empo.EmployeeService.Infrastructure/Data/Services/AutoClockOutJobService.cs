using Empo.EmployeeService.Application.Attendence.ServiceInterface;
using Empo.EmployeeService.Application.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Empo.EmployeeService.Infrastructure.Data.Services;


/// Multi-tenant background job service that closes unclosed attendance sessions from prior dates.
public class AutoClockOutJobService : IAutoClockOutJobService
{
    private const string AutoClockOutDeviceLabel = "System (Auto)";

    private readonly EmployeeContext _dbContext;
    private readonly ILogger<AutoClockOutJobService> _logger;

    public AutoClockOutJobService(
        EmployeeContext dbContext,
        ILogger<AutoClockOutJobService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<int> CloseStaleSessionsAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        var tenants = await _dbContext.Tenant
            .AsNoTracking()
            .Where(t => t.IsActive)
            .Select(t => new { t.Id, t.TimeZoneId })
            .ToListAsync(cancellationToken);

        if (tenants.Count == 0)
            return 0;

        var tenantTodayById = new Dictionary<Guid, DateOnly>(tenants.Count);
        foreach (var tenant in tenants)
        {
            tenantTodayById[tenant.Id] = ResolveTenantLocalDate(utcNow, tenant.TimeZoneId, _logger, tenant.Id);
        }

        var maxTenantToday = tenantTodayById.Values.Max();

        // Background execution has no HTTP tenant context, so bypass the global tenant filter explicitly.
        var candidateSessions = await _dbContext.Attendence
            .IgnoreQueryFilters()
            .Where(a => a.Status == AttendanceSessionStatus.Active && a.Date < maxTenantToday)
            .ToListAsync(cancellationToken);

        var closedCount = 0;
        foreach (var session in candidateSessions)
        {
            if (!tenantTodayById.TryGetValue(session.TenantId, out var tenantToday) || session.Date >= tenantToday)
                continue;

            session.ClockOutTime = session.ClockInTime;
            session.WorkedHours = 0;
            session.Status = AttendanceSessionStatus.InActive;
            session.IsAutoClockedOut = true;
            session.AutoClockedOutAtUtc = utcNow;
            session.ClockOutDevice = AutoClockOutDeviceLabel;
            closedCount++;
        }

        if (closedCount > 0)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Auto clock-out closed {ClosedCount} stale attendance session(s) across {TenantCount} active tenant(s).",
                closedCount, tenants.Count);
        }

        return closedCount;
    }

    internal static DateOnly ResolveTenantLocalDate(
        DateTime utcNow,
        string? timeZoneId,
        ILogger? logger = null,
        Guid? tenantId = null)
    {
        if (string.IsNullOrWhiteSpace(timeZoneId))
            return DateOnly.FromDateTime(utcNow);

        if (TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId.Trim(), out var timeZone))
            return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utcNow, timeZone));

        logger?.LogWarning("Unrecognized TimeZoneId '{TimeZoneId}' for tenant {TenantId}; falling back to UTC.",
            timeZoneId, tenantId);
        return DateOnly.FromDateTime(utcNow);
    }
}
