using Triad.Io.Api.AI;
using Triad.Io.Api.Contracts;
using Triad.Io.Api.Extensions;
using Triad.Io.Api.Infrastructure.Mongo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Triad.Io.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class ChatController(MongoContext context, IAiChatClient aiChatClient) : ControllerBase
{
    [HttpPost("send")]
    public async Task<ActionResult> Send([FromBody] ChatRequest request, CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        var agent = await context.Agents.Find(x => x.Id == request.AgentId).FirstOrDefaultAsync(cancellationToken);
        if (agent is null)
        {
            return NotFound("Agent not found.");
        }

        try
        {
            var responseText = await aiChatClient.GenerateResponseAsync(tenantId, agent, request.Message, cancellationToken);
            return Ok(new
            {
                request.Message,
                response = responseText,
                timestampUtc = DateTime.UtcNow
            });
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = ex.Message });
        }
    }
}

