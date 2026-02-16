using CodeName.Domain.Agents;

namespace CodeName.Api.AI;

public interface IAiChatClient
{
    Task<string> GenerateResponseAsync(string tenantId, AiAgent agent, string message, CancellationToken cancellationToken);
}
