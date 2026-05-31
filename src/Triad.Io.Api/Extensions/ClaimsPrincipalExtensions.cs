using System.Security.Claims;
using Triad.Io.Api.Infrastructure.Security;

namespace Triad.Io.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string GetUserId(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? principal.FindFirstValue("sub")
        ?? principal.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)
        ?? string.Empty;

    public static string GetUserEmail(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(ClaimTypes.Email)
        ?? principal.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email)
        ?? string.Empty;

    public static string GetTenantId(this ClaimsPrincipal principal)
    {
        if (IsPlatformAdmin(principal) && !string.IsNullOrWhiteSpace(PreviewTenantContext.TenantId))
        {
            return PreviewTenantContext.TenantId!;
        }

        return principal.FindFirstValue("tenant_id") ?? string.Empty;
    }

    public static string GetTenantPrefix(this ClaimsPrincipal principal)
    {
        if (IsPlatformAdmin(principal) && !string.IsNullOrWhiteSpace(PreviewTenantContext.TenantPrefix))
        {
            return PreviewTenantContext.TenantPrefix!;
        }

        return principal.FindFirstValue("tenant_prefix") ?? string.Empty;
    }

    private static bool IsPlatformAdmin(ClaimsPrincipal principal)
    {
        var role = principal.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        return string.Equals(role, "PlatformAdmin", StringComparison.OrdinalIgnoreCase);
    }
}
