namespace Triad.Io.Domain.Accounts;

public sealed class SegmentDefinition
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    public string MatrixVersion { get; set; } = "2026.05-v2";
    public List<string> EnabledFeatures { get; set; } = [];
}
