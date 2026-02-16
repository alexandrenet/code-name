using CodeName.Api.Extensions;
using CodeName.Api.Infrastructure.Mongo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace CodeName.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class AgentsController(MongoContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> GetAvailable(CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        var subscription = await context.TenantSubscriptions
            .Find(x => x.TenantId == tenantId && x.IsActive)
            .FirstOrDefaultAsync(cancellationToken);

        var planId = subscription?.PlanId;

        var agents = await context.Agents
            .Find(x => x.IsGeneric || (planId != null && x.VisiblePlanIds.Contains(planId)))
            .ToListAsync(cancellationToken);

        return Ok(agents);
    }
}
