using Triad.Io.Api.Contracts;
using Triad.Io.Api.Infrastructure.Mongo;
using Triad.Io.Domain.Agents;
using Triad.Io.Domain.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Triad.Io.Api.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.PlatformAdmin))]
[Route("api/admin")]
public sealed class AdminController(MongoContext context) : ControllerBase
{
    [HttpGet("accounts")]
    public async Task<ActionResult> GetAccounts(CancellationToken cancellationToken)
    {
        var accounts = await context.Accounts.Find(Builders<Triad.Io.Domain.Accounts.Account>.Filter.Empty).ToListAsync(cancellationToken);
        return Ok(accounts);
    }

    [HttpGet("accounts/{accountId}/users")]
    public async Task<ActionResult> GetAccountUsers(string accountId, CancellationToken cancellationToken)
    {
        var users = await context.Users.Find(x => x.AccountId == accountId).ToListAsync(cancellationToken);
        return Ok(users);
    }

    [HttpPost("agents")]
    public async Task<ActionResult> CreateAgent([FromBody] CreateAgentRequest request, CancellationToken cancellationToken)
    {
        var agent = new AiAgent
        {
            Name = request.Name,
            Description = request.Description,
            IsGeneric = request.IsGeneric,
            VisiblePlanIds = request.VisiblePlanIds,
            Policy = new AiAgentPolicy
            {
                AllowedActionsTemplate = request.AllowedActionsTemplate,
                ForbiddenActionsTemplate = request.ForbiddenActionsTemplate,
                KnowledgeBaseSummary = request.KnowledgeBaseSummary
            }
        };

        await context.Agents.InsertOneAsync(agent, cancellationToken: cancellationToken);
        return Ok(agent);
    }
}

