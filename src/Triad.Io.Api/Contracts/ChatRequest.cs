namespace Triad.Io.Api.Contracts;

public sealed class ChatRequest
{
    public string AgentId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

