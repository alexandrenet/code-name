namespace Triad.Io.Domain.Agents;

public sealed class AiAgentPolicy
{
    public string AllowedActionsTemplate { get; set; } = string.Empty;
    public string ForbiddenActionsTemplate { get; set; } = string.Empty;
    public string KnowledgeBaseSummary { get; set; } = string.Empty;
}

