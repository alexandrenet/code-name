using Triad.Io.Domain.Common;

namespace Triad.Io.Domain.Runtime;

public sealed class GeneratedArtifact : TenantScopedEntity
{
    public GeneratedArtifactType Type { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string RelativeDirectory { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

