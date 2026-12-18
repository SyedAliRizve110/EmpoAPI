using Empo.EmployeeService.Application.Attendence.ServiceInterface;

namespace Empo.EmloyeeService.Api.BackgroundJobs;

/// Runs the attendance auto clock-out catch-up on startup and periodically on a configurable interval.
public class NightlyAttendanceCleanupWorker : BackgroundService
{
    private const int DefaultIntervalMinutes = 60;
    private const int MinimumIntervalMinutes = 5;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NightlyAttendanceCleanupWorker> _logger;
    private readonly TimeSpan _interval;

    public NightlyAttendanceCleanupWorker(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<NightlyAttendanceCleanupWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;

        var configuredMinutes = configuration.GetValue<int?>("Jobs:AutoClockOutIntervalMinutes") ?? DefaultIntervalMinutes;
        var intervalMinutes = Math.Max(MinimumIntervalMinutes, configuredMinutes);
        _interval = TimeSpan.FromMinutes(intervalMinutes);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            return;
        }

        // Immediate catch-up handles servers waking up after idle sleep.
        await RunOnceSafelyAsync(stoppingToken);

        using var timer = new PeriodicTimer(_interval);
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await RunOnceSafelyAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal application shutdown.
        }
    }

    private async Task RunOnceSafelyAsync(CancellationToken stoppingToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var jobService = scope.ServiceProvider.GetRequiredService<IAutoClockOutJobService>();
            await jobService.CloseStaleSessionsAsync(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Shutting down cleanly.
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "NightlyAttendanceCleanupWorker failed while closing stale attendance sessions.");
        }
    }
}
