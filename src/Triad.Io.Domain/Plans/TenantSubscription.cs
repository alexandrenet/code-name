using Triad.Io.Domain.Common;

namespace Triad.Io.Domain.Plans;

public sealed class TenantSubscription : TenantScopedEntity
{
    public string PlanId { get; set; } = string.Empty;
    public DateTime? ActivatedAtUtc { get; set; }
    public DateTime? ExpiresAtUtc { get; set; }
    public bool IsActive { get; set; }
}

