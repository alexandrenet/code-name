namespace Triad.Io.Domain.Agents;

public sealed class AiAgent
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsGeneric { get; set; }
    public string Provider { get; set; } = "Gemini";
    public List<string> VisiblePlanIds { get; set; } = [];
    public AiAgentPolicy Policy { get; set; } = new();
}

