namespace Triad.Io.Domain.Tenants;

public sealed class Tenant
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Prefix { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public bool IsLegalEntity { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public bool AcceptedTrialAgreement { get; set; }
    public DateTime TrialStartUtc { get; set; } = DateTime.UtcNow;
    public DateTime TrialEndUtc { get; set; } = DateTime.UtcNow.AddDays(30);
}

