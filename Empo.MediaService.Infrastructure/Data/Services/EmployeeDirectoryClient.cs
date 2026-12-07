using System.Net.Http.Headers;
using System.Net.Http.Json;
using Empo.MediaService.Application.Media;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Empo.MediaService.Infrastructure.Data.Services;

public class EmployeeDirectoryClient : IEmployeeDirectoryClient
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<EmployeeDirectoryClient> _logger;

    public EmployeeDirectoryClient(
        HttpClient httpClient,
        IMemoryCache cache,
        IConfiguration configuration,
        IHttpContextAccessor httpContextAccessor,
        ILogger<EmployeeDirectoryClient> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _configuration = configuration;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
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

        var missingIds = new List<Guid>();
        foreach (var id in distinctIds)
        {
            if (_cache.TryGetValue(GetCacheKey(id), out UserSummaryDto? cached) && cached != null)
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

        var baseUri = ResolveBaseUri();
        if (baseUri == null)
            return result;

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(baseUri, "api/employee/user-summaries"))
            {
                Content = JsonContent.Create(new { userIds = missingIds })
            };

            var authHeader = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
            if (!string.IsNullOrWhiteSpace(authHeader) &&
                AuthenticationHeaderValue.TryParse(authHeader, out var parsedAuth))
            {
                request.Headers.Authorization = parsedAuth;
            }

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromSeconds(2.5));

            using var response = await _httpClient.SendAsync(request, cts.Token);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "EmployeeService user-summaries returned status {StatusCode} for {Count} ids.",
                    (int)response.StatusCode,
                    missingIds.Count);
                return result;
            }

            var summaries = await response.Content.ReadFromJsonAsync<List<UserSummaryDto>>(cancellationToken: cts.Token);
            if (summaries == null || summaries.Count == 0)
                return result;

            var cacheMinutes = _configuration.GetValue<int?>("EmployeeService:CacheMinutes") ?? 10;
            if (cacheMinutes < 1) cacheMinutes = 10;

            var entryOptions = new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(cacheMinutes),
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(cacheMinutes * 3)
            };

            foreach (var summary in summaries)
            {
                result[summary.UserId] = summary;
                _cache.Set(GetCacheKey(summary.UserId), summary, entryOptions);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch user summaries from EmployeeService; falling back to empty names.");
        }

        return result;
    }

    private Uri? ResolveBaseUri()
    {
        var baseUrl = _configuration["EmployeeService:BaseUrl"] ?? "https://localhost:7208";
        return Uri.TryCreate(baseUrl.TrimEnd('/') + "/", UriKind.Absolute, out var uri) ? uri : null;
    }

    private static string GetCacheKey(Guid userId) => $"employee-directory:user-summary:{userId}";
}
