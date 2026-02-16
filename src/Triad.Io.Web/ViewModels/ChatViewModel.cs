namespace Triad.Io.Web.ViewModels;

public sealed class ChatViewModel
{
    public string AgentId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Response { get; set; }
}

