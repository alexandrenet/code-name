namespace Triad.Io.Domain.Common;

public abstract class TenantScopedEntity : AuditableEntity
{
    public string TenantId { get; set; } = string.Empty;
    public string TenantPrefix { get; set; } = string.Empty;
}

