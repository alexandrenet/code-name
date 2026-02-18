using Triad.Io.Domain.Common;

namespace Triad.Io.Domain.Plans;

public sealed class AccountPlanSubscription : TenantScopedEntity
{
    public string PlanId { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public DateTime ContractedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ValidUntilUtc { get; set; } = DateTime.UtcNow.AddMonths(1);
    public string ContractedByUserId { get; set; } = string.Empty;
    public string ContractedByUserEmail { get; set; } = string.Empty;
    public bool IsTrial { get; set; }
    public bool IsActive { get; set; }
}
