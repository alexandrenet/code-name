using System.Security.Claims;

namespace Triad.Io.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string GetTenantId(this ClaimsPrincipal principal) =>
        principal.FindFirstValue("tenant_id") ?? string.Empty;

    public static string GetTenantPrefix(this ClaimsPrincipal principal) =>
        principal.FindFirstValue("tenant_prefix") ?? string.Empty;
}

