namespace Triad.Io.Api.Infrastructure.Security;

public static class PreviewTenantContext
{
    private static readonly AsyncLocal<string?> TenantIdSlot = new();
    private static readonly AsyncLocal<string?> TenantPrefixSlot = new();

    public static string? TenantId => TenantIdSlot.Value;
    public static string? TenantPrefix => TenantPrefixSlot.Value;

    public static void Set(string tenantId, string tenantPrefix)
    {
        TenantIdSlot.Value = tenantId;
        TenantPrefixSlot.Value = tenantPrefix;
    }

    public static void Clear()
    {
        TenantIdSlot.Value = null;
        TenantPrefixSlot.Value = null;
    }
}
