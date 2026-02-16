using CodeName.Api.Contracts;
using CodeName.Api.Infrastructure.Mongo;
using CodeName.Domain.Agents;
using CodeName.Domain.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace CodeName.Api.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.PlatformAdmin))]
[Route("api/admin")]
public sealed class AdminController(MongoContext context) : ControllerBase
{
    [HttpGet("tenants")]
    public async Task<ActionResult> GetTenants(CancellationToken cancellationToken)
    {
        var tenants = await context.Tenants.Find(Builders<CodeName.Domain.Tenants.Tenant>.Filter.Empty).ToListAsync(cancellationToken);
        return Ok(tenants);
    }

    [HttpGet("tenants/{tenantId}/users")]
    public async Task<ActionResult> GetTenantUsers(string tenantId, CancellationToken cancellationToken)
    {
        var users = await context.Users.Find(x => x.TenantId == tenantId).ToListAsync(cancellationToken);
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
