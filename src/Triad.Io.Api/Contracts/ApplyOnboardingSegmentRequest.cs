namespace Triad.Io.Api.Contracts;

public sealed class ApplyOnboardingSegmentRequest
{
    public string SegmentId { get; set; } = string.Empty;
    public string? Cnae { get; set; }
}
