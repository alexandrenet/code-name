using Triad.Io.Domain.Common;

namespace Triad.Io.Domain.Security;

public sealed class SegmentAuditEvent : AuditableEntity
{
    public string ActorUserId { get; set; } = string.Empty;
    public string ActorEmail { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string SegmentId { get; set; } = string.Empty;
    public string SegmentCode { get; set; } = string.Empty;
    public string BeforeJson { get; set; } = string.Empty;
    public string AfterJson { get; set; } = string.Empty;
}
