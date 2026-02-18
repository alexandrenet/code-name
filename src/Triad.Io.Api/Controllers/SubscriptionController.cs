using Triad.Io.Api.Contracts;
using Triad.Io.Api.Extensions;
using Triad.Io.Api.Infrastructure.Mongo;
using Triad.Io.Domain.Plans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Triad.Io.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class SubscriptionController(MongoContext context) : ControllerBase
{
    [HttpPost("activate")]
    public async Task<ActionResult> Activate([FromBody] ActivatePlanRequest request, CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        var tenantPrefix = User.GetTenantPrefix();
        if (string.IsNullOrWhiteSpace(tenantId))
        {
            return Unauthorized();
        }

        var plan = await context.Plans.Find(x => x.Id == request.PlanId).FirstOrDefaultAsync(cancellationToken);
        if (plan is null)
        {
            return NotFound("Plan not found.");
        }

        var filter = Builders<AccountPlanSubscription>.Filter.Where(x => x.AccountId == tenantId);
        var subscription = new AccountPlanSubscription
        {
            AccountId = tenantId,
            TenantPrefix = tenantPrefix,
            PlanId = plan.Id,
            PlanName = plan.Name,
            ContractedAtUtc = DateTime.UtcNow,
            ValidUntilUtc = DateTime.UtcNow.AddMonths(1),
            ContractedByUserId = User.GetUserId(),
            ContractedByUserEmail = User.GetUserEmail(),
            IsTrial = false,
            IsActive = true,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await context.AccountPlanSubscriptions.ReplaceOneAsync(filter, subscription, new ReplaceOptions { IsUpsert = true }, cancellationToken);
        return Ok(subscription);
    }
}

