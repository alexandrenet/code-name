using Triad.Io.Domain.Runtime;

namespace Triad.Io.Api.Services;

public sealed class ArtifactNamingService
{
    public string BuildFileName(string prefix, GeneratedArtifactType type, string name)
    {
        var normalized = name.Trim().ToLowerInvariant().Replace(' ', '-');
        var typeLabel = type switch
        {
            GeneratedArtifactType.Screen => "screen",
            GeneratedArtifactType.Class => "class",
            GeneratedArtifactType.Collection => "collection",
            GeneratedArtifactType.Workflow => "workflow",
            _ => "artifact"
        };

        return $"{prefix}-{typeLabel}-{normalized}";
    }
}

