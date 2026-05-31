using Triad.Io.Domain.Common;

namespace Triad.Io.Domain.Accounts;

public sealed class AccountProvisioningTemplate : TenantScopedEntity
{
    public string SegmentCode { get; set; } = string.Empty;
    public string FeatureKey { get; set; } = string.Empty;
    public string ModuleKey { get; set; } = string.Empty;
    public string TemplateName { get; set; } = string.Empty;
    public string TemplatePayloadJson { get; set; } = "{}";
}
