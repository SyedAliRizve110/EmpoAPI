using Empo.EmployeeService.Application.Tenant.Models;
using Empo.EmployeeService.Application.Tenant.UpdateCurrentTenant;

namespace Empo.EmployeeService.Application.Tenant.ServiceInterface;

public interface ITenantService
{
    Task<bool> IsSlugExistsAsync(string slug, CancellationToken cancellationToken = default);
    Task<bool> IsEmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task<EmailVerificationOtpModel?> GetLatestActiveOtpByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task SaveRegistrationOtpAsync(string normalizedEmail, string otpHash, DateTime expiresAt, CancellationToken cancellationToken = default);
    Task IncrementOtpAttemptAsync(Guid otpId, int maxAttempts, CancellationToken cancellationToken = default);
    Task<TenantWorkspaceCreatedResult> CreateTenantWorkspaceAsync(CreateTenantWorkspaceModel workspace, CancellationToken cancellationToken = default);
    Task<TenantModel?> GetTenantByIdAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<TenantModel?> UpdateTenantAsync(Guid tenantId, UpdateTenantRequest request, CancellationToken cancellationToken = default);
}
