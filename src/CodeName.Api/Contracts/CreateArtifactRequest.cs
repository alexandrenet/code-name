using CodeName.Domain.Runtime;

namespace CodeName.Api.Contracts;

public sealed class CreateArtifactRequest
{
    public GeneratedArtifactType Type { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}
