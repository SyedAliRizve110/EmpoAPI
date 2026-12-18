using Microsoft.AspNetCore.Authorization;

namespace Empo.BuildingBlocks.Infrastructure.Configuration.Auth;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(params string[] permissions)
        : base(policy: PermissionPolicyProvider.PolicyPrefix + string.Join('|', permissions.Where(p => !string.IsNullOrWhiteSpace(p))))
    {
    }
}
