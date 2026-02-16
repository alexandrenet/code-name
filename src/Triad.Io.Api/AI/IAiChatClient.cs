using Triad.Io.Domain.Agents;

namespace Triad.Io.Api.AI;

public interface IAiChatClient
{
    Task<string> GenerateResponseAsync(string tenantId, AiAgent agent, string message, CancellationToken cancellationToken);
}

