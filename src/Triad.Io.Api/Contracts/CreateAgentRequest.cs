namespace Triad.Io.Api.Contracts;

public sealed class CreateAgentRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsGeneric { get; set; }
    public List<string> VisiblePlanIds { get; set; } = [];
    public string AllowedActionsTemplate { get; set; } = string.Empty;
    public string ForbiddenActionsTemplate { get; set; } = string.Empty;
    public string KnowledgeBaseSummary { get; set; } = string.Empty;
}

