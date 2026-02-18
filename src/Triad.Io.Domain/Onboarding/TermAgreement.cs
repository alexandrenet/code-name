using Triad.Io.Domain.Common;

namespace Triad.Io.Domain.Onboarding;

public sealed class TermAgreement : TenantScopedEntity
{
    public bool IsActive { get; set; } = true;
    public string LegalTermVersion { get; set; } = "v1";
    public DateTime AcceptedAtUtc { get; set; } = DateTime.UtcNow;
    public string AcceptedByName { get; set; } = string.Empty;
    public string AcceptedByEmail { get; set; } = string.Empty;
    public bool IsTrialAgreement { get; set; } = true;
}
