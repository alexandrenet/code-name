using Triad.Io.Api.Authorization;
using Triad.Io.Api.Contracts;
using Triad.Io.Api.Extensions;
using Triad.Io.Api.Infrastructure.Mongo;
using Triad.Io.Domain.Accounts;
using Triad.Io.Domain.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Triad.Io.Api.Controllers;

[ApiController]
[Route("api/admin/tenant")]
[Authorize(Roles = RolePolicies.TenantAdministrators)]
public sealed class TenantAdminController(MongoContext context) : ControllerBase
{
    // GET /api/admin/tenant/overview
    [HttpGet("overview")]
    public async Task<ActionResult<TenantOverviewResponse>> GetOverview()
    {
        var accountId = User.GetAccountId();
        if (string.IsNullOrWhiteSpace(accountId)) return Unauthorized();

        var account = await context.Accounts
            .Find(a => a.Id == accountId)
            .FirstOrDefaultAsync();
        if (account is null) return NotFound();

        var totalUsers = (int)await context.Users
            .CountDocumentsAsync(Builders<UserAccount>.Filter.Eq(u => u.AccountId, accountId));

        return Ok(new TenantOverviewResponse(
            account.Id,
            account.DisplayName,
            account.Subscription.PlanCode,
            totalUsers,
            account.CreatedAt));
    }

    // PUT /api/admin/tenant/display-name
    [HttpPut("display-name")]
    public async Task<ActionResult<TenantOverviewResponse>> UpdateDisplayName([FromBody] UpdateTenantDisplayNameRequest request)
    {
        var accountId = User.GetAccountId();
        if (string.IsNullOrWhiteSpace(accountId)) return Unauthorized();

        var displayName = (request.DisplayName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(displayName))
        {
            return BadRequest(new { error = "display_name_required" });
        }

        if (displayName.Length > 80)
        {
            return BadRequest(new { error = "display_name_too_long" });
        }

        var update = Builders<Account>.Update.Set(a => a.DisplayName, displayName);
        var result = await context.Accounts.UpdateOneAsync(a => a.Id == accountId, update);
        if (result.MatchedCount == 0) return NotFound();

        // Return updated overview for convenience (keeps UI logic simple)
        var account = await context.Accounts.Find(a => a.Id == accountId).FirstOrDefaultAsync();
        if (account is null) return NotFound();

        var totalUsers = (int)await context.Users.CountDocumentsAsync(Builders<UserAccount>.Filter.Eq(u => u.AccountId, accountId));

        return Ok(new TenantOverviewResponse(account.Id, account.DisplayName, account.Subscription.PlanCode, totalUsers, account.CreatedAt));
    }

    // GET /api/admin/tenant/security
    [HttpGet("security")]
    public async Task<ActionResult<TenantSecuritySettingsResponse>> GetSecurity()
    {
        var accountId = User.GetAccountId();
        if (string.IsNullOrWhiteSpace(accountId)) return Unauthorized();

        var account = await context.Accounts
            .Find(a => a.Id == accountId)
            .FirstOrDefaultAsync();
        if (account is null) return NotFound();

        var s = account.SecuritySettings;
        return Ok(new TenantSecuritySettingsResponse(
            s.SessionTimeoutMinutes,
            s.RequirePasswordChange,
            s.MinPasswordLength));
    }

    // PUT /api/admin/tenant/security
    [HttpPut("security")]
    public async Task<ActionResult> UpdateSecurity([FromBody] UpdateSecuritySettingsRequest request)
    {
        var accountId = User.GetAccountId();
        if (string.IsNullOrWhiteSpace(accountId)) return Unauthorized();

        var update = Builders<Account>.Update
            .Set(a => a.SecuritySettings.SessionTimeoutMinutes, request.SessionTimeoutMinutes)
            .Set(a => a.SecuritySettings.RequirePasswordChange, request.RequirePasswordChange)
            .Set(a => a.SecuritySettings.MinPasswordLength, request.MinPasswordLength);

        var result = await context.Accounts.UpdateOneAsync(a => a.Id == accountId, update);
        if (result.MatchedCount == 0) return NotFound();

        return NoContent();
    }

    // GET /api/admin/tenant/custom-types
    [HttpGet("custom-types")]
    public async Task<ActionResult<TenantCustomTypesResponse>> GetCustomTypes()
    {
        var accountId = User.GetAccountId();
        if (string.IsNullOrWhiteSpace(accountId)) return Unauthorized();

        var account = await context.Accounts
            .Find(a => a.Id == accountId)
            .FirstOrDefaultAsync();
        if (account is null) return NotFound();

        var ct = account.CustomTypes;
        var stages = ct.DealStages
            .Select(s => new DealStageConfigDto(s.Name, s.Color))
            .ToList();

        return Ok(new TenantCustomTypesResponse(ct.ContactTypes, stages, ct.ActivityTypes));
    }

    // PUT /api/admin/tenant/custom-types
    [HttpPut("custom-types")]
    public async Task<ActionResult> UpdateCustomTypes([FromBody] UpdateCustomTypesRequest request)
    {
        var accountId = User.GetAccountId();
        if (string.IsNullOrWhiteSpace(accountId)) return Unauthorized();

        var dealStages = request.DealStages
            .Select(d => new DealStageConfig(d.Name, d.Color))
            .ToList();

        var update = Builders<Account>.Update
            .Set(a => a.CustomTypes.ContactTypes, request.ContactTypes)
            .Set(a => a.CustomTypes.DealStages, dealStages)
            .Set(a => a.CustomTypes.ActivityTypes, request.ActivityTypes);

        var result = await context.Accounts.UpdateOneAsync(a => a.Id == accountId, update);
        if (result.MatchedCount == 0) return NotFound();

        return NoContent();
    }
}
