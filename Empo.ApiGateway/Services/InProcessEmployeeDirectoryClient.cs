using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Employees.ServiceInterface;
using Empo.MediaService.Application.Media;
using Microsoft.Extensions.Caching.Memory;

namespace Empo.ApiGateway.Services;

/// <summary>
/// Resolves user summaries directly via EmployeeService in memory when both
/// microservices run inside Empo.ApiGateway, avoiding loopback HTTP timeouts.
/// </summary>
public class InProcessEmployeeDirectoryClient : IEmployeeDirectoryClient
{
    private readonly IEmployeeService _employeeService;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _configuration;
    private readonly IUserContextService _userContextService;

    public InProcessEmployeeDirectoryClient(
        IEmployeeService employeeService,
        IMemoryCache cache,
        IConfiguration configuration,
        IUserContextService userContextService)
    {
        _employeeService = employeeService;
        _cache = cache;
        _configuration = configuration;
        _userContextService = userContextService;
    }

    public async Task<Dictionary<Guid, UserSummaryDto>> GetUserSummariesAsync(
        IEnumerable<Guid> userIds,
        CancellationToken cancellationToken = default)
    {
        var distinctIds = userIds?
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList() ?? new List<Guid>();

        var result = new Dictionary<Guid, UserSummaryDto>();
        if (distinctIds.Count == 0)
            return result;

        var tenantId = _userContextService.GetTenantId() ?? Guid.Empty;
        var missingIds = new List<Guid>();
        foreach (var id in distinctIds)
        {
            if (_cache.TryGetValue(GetCacheKey(tenantId, id), out UserSummaryDto? cached) && cached != null)
            {
                result[id] = cached;
            }
            else
            {
                missingIds.Add(id);
            }
        }

        if (missingIds.Count == 0)
            return result;

        var fetched = await _employeeService.GetUserSummariesAsync(missingIds);
        var cacheMinutes = _configuration.GetValue<int?>("EmployeeService:CacheMinutes") ?? 10;

        foreach (var item in fetched)
        {
            var dto = new UserSummaryDto
            {
                UserId = item.UserId,
                EmployeeId = item.EmployeeId,
                FullName = item.FullName,
                Email = item.Email
            };

            _cache.Set(GetCacheKey(tenantId, dto.UserId), dto, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(cacheMinutes),
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(cacheMinutes * 3)
            });

            result[dto.UserId] = dto;
        }

        return result;
    }

    private static string GetCacheKey(Guid tenantId, Guid userId) => $"user-summary:{tenantId:D}:{userId:D}";
}
