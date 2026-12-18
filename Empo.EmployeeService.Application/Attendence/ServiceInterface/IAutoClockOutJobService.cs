namespace Empo.EmployeeService.Application.Attendence.ServiceInterface;

/// <summary>
/// Closes stale active attendance sessions from prior dates across active tenants.
/// </summary>
public interface IAutoClockOutJobService
{
    Task<int> CloseStaleSessionsAsync(CancellationToken cancellationToken = default);
}
