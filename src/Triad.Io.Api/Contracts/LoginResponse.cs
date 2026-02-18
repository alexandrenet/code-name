namespace Triad.Io.Api.Contracts;

public sealed class LoginResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public string Role { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public string TenantPrefix { get; set; } = string.Empty;
    public string PreferredCulture { get; set; } = "en";
    public string PreferredRegionCode { get; set; } = "US";
}

