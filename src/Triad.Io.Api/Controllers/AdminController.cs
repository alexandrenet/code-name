using Triad.Io.Api.Contracts;
using Triad.Io.Api.Extensions;
using Triad.Io.Api.Infrastructure.Mongo;
using Triad.Io.Domain.Agents;
using Triad.Io.Domain.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.Json;

namespace Triad.Io.Api.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.PlatformAdmin))]
[Route("api/admin")]
public sealed class AdminController(MongoContext context) : ControllerBase
{
    [HttpGet("overview")]
    public async Task<ActionResult> GetOverview([FromQuery] int? days, CancellationToken cancellationToken)
    {
        var periodDays = Math.Clamp(days ?? 30, 7, 365);
        var periodStart = DateTime.UtcNow.AddDays(-periodDays);
        var nowUtc = DateTime.UtcNow;

        var totalAccounts = await context.Accounts.CountDocumentsAsync(Builders<Triad.Io.Domain.Accounts.Account>.Filter.Empty, cancellationToken: cancellationToken);
        var activeUsers = await context.Users.CountDocumentsAsync(x => x.IsActive, cancellationToken: cancellationToken);
        var activeSubscriptions = await context.AccountPlanSubscriptions.CountDocumentsAsync(
            x => x.IsActive && x.ValidUntilUtc >= nowUtc, cancellationToken: cancellationToken);
        var trials = await context.AccountPlanSubscriptions.CountDocumentsAsync(x => x.IsTrial, cancellationToken: cancellationToken);

        var pendingPasswordSetups = await context.RegistrationRequests.CountDocumentsAsync(
            x => x.Status == "PENDING_PASSWORD_SETUP", cancellationToken: cancellationToken);

        var recentSecurityEvents = await context.SecurityAuditEvents.CountDocumentsAsync(
            x => x.EventType == "PASSWORD_CHANGE" && x.CreatedAtUtc >= DateTime.UtcNow.AddDays(-7), cancellationToken: cancellationToken);

        var activeSubs = await context.AccountPlanSubscriptions.Find(x => x.IsActive && x.ValidUntilUtc >= nowUtc).ToListAsync(cancellationToken);
        var planIds = activeSubs.Select(x => x.PlanId).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
        var planMap = (await context.Plans.Find(x => planIds.Contains(x.Id)).ToListAsync(cancellationToken))
            .ToDictionary(x => x.Id, x => x.MonthlyAmount);
        var mrr = activeSubs.Sum(sub => planMap.TryGetValue(sub.PlanId, out var amount) ? amount : 0m);

        var expiredInPeriod = await context.AccountPlanSubscriptions.CountDocumentsAsync(
            x => x.ValidUntilUtc >= periodStart && x.ValidUntilUtc <= nowUtc && !x.IsActive,
            cancellationToken: cancellationToken);
        var churnBase = (double)(activeSubscriptions + expiredInPeriod);
        var churnRate = churnBase <= 0 ? 0 : Math.Round((double)expiredInPeriod / churnBase * 100.0, 2);

        var operationalHealth = pendingPasswordSetups switch
        {
            0 => "healthy",
            <= 5 => "warning",
            _ => "critical"
        };

        int? pendingCampaigns = null;
        try
        {
            var collections = await context.Accounts.Database.ListCollectionNames().ToListAsync(cancellationToken);
            if (collections.Contains("ad_campaigns"))
            {
                var adCampaigns = context.Accounts.Database.GetCollection<BsonDocument>("ad_campaigns");
                pendingCampaigns = (int)await adCampaigns.CountDocumentsAsync(
                    Builders<BsonDocument>.Filter.Eq("status", "pending_publication"),
                    cancellationToken: cancellationToken);
            }
        }
        catch
        {
            pendingCampaigns = null;
        }

        var plansRaw = await context.AccountPlanSubscriptions.Aggregate()
            .Group(x => x.PlanName, g => new { PlanName = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var planDistribution = plansRaw.ToDictionary(
            x => string.IsNullOrWhiteSpace(x.PlanName) ? "unknown" : x.PlanName.ToLowerInvariant(),
            x => x.Count);

        return Ok(new
        {
            totalAccounts,
            activeUsers,
            activeSubscriptions,
            trials,
            pendingPasswordSetups,
            recentSecurityEvents,
            planDistribution,
            periodDays,
            mrr,
            churnRate,
            operationalHealth,
            pendingCampaigns
        });
    }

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

    [HttpGet("segments")]
    public async Task<ActionResult> GetSegments(CancellationToken cancellationToken)
    {
        var segments = await context.Segments
            .Find(Builders<Triad.Io.Domain.Accounts.SegmentDefinition>.Filter.Empty)
            .SortBy(x => x.Name)
            .ToListAsync(cancellationToken);
        return Ok(segments);
    }

    [HttpPost("segments")]
    public async Task<ActionResult> CreateSegment([FromBody] SegmentUpsertRequest request, CancellationToken cancellationToken)
    {
        var code = (request.Code ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(code)) return BadRequest("code_required");
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("name_required");

        var exists = await context.Segments.Find(x => x.Code == code).AnyAsync(cancellationToken);
        if (exists) return Conflict("segment_code_already_exists");

        var segment = new Triad.Io.Domain.Accounts.SegmentDefinition
        {
            Code = code,
            Name = request.Name.Trim(),
            Description = (request.Description ?? string.Empty).Trim(),
            IsActive = request.IsActive,
            IsDefault = request.IsDefault,
            MatrixVersion = string.IsNullOrWhiteSpace(request.MatrixVersion) ? "2026.05-v2" : request.MatrixVersion.Trim(),
            EnabledFeatures = request.EnabledFeatures?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? []
        };

        await context.Segments.InsertOneAsync(segment, cancellationToken: cancellationToken);
        await AuditSegmentChangeAsync("CREATE", segment.Id, segment.Code, null, segment, cancellationToken);
        return Created($"/api/admin/segments/{segment.Id}", segment);
    }

    [HttpPut("segments/{id}")]
    public async Task<ActionResult> UpdateSegment(string id, [FromBody] SegmentUpsertRequest request, CancellationToken cancellationToken)
    {
        var segment = await context.Segments.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
        if (segment is null) return NotFound("segment_not_found");
        var before = CloneSegment(segment);

        var code = (request.Code ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(code)) return BadRequest("code_required");
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("name_required");

        var duplicateCode = await context.Segments.Find(x => x.Code == code && x.Id != id).AnyAsync(cancellationToken);
        if (duplicateCode) return Conflict("segment_code_already_exists");

        var update = Builders<Triad.Io.Domain.Accounts.SegmentDefinition>.Update
            .Set(x => x.Code, code)
            .Set(x => x.Name, request.Name.Trim())
            .Set(x => x.Description, (request.Description ?? string.Empty).Trim())
            .Set(x => x.IsActive, request.IsActive)
            .Set(x => x.IsDefault, request.IsDefault)
            .Set(x => x.MatrixVersion, string.IsNullOrWhiteSpace(request.MatrixVersion) ? "2026.05-v2" : request.MatrixVersion.Trim())
            .Set(x => x.EnabledFeatures, request.EnabledFeatures?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? []);

        await context.Segments.UpdateOneAsync(x => x.Id == id, update, cancellationToken: cancellationToken);
        var updated = await context.Segments.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
        if (updated is not null)
        {
            await AuditSegmentChangeAsync("UPDATE", updated.Id, updated.Code, before, updated, cancellationToken);
        }
        return Ok(updated);
    }

    [HttpDelete("segments/{id}")]
    public async Task<ActionResult> DeleteSegment(string id, CancellationToken cancellationToken)
    {
        var existing = await context.Segments.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
        if (existing is null) return NotFound("segment_not_found");
        var result = await context.Segments.DeleteOneAsync(x => x.Id == id, cancellationToken);
        if (result.DeletedCount == 0) return NotFound("segment_not_found");
        await AuditSegmentChangeAsync("DELETE", existing.Id, existing.Code, existing, null, cancellationToken);
        return NoContent();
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

    private async Task AuditSegmentChangeAsync(
        string action,
        string segmentId,
        string segmentCode,
        Triad.Io.Domain.Accounts.SegmentDefinition? before,
        Triad.Io.Domain.Accounts.SegmentDefinition? after,
        CancellationToken cancellationToken)
    {
        var audit = new SegmentAuditEvent
        {
            ActorUserId = User.GetUserId(),
            ActorEmail = User.GetUserEmail(),
            Action = action,
            SegmentId = segmentId,
            SegmentCode = segmentCode,
            BeforeJson = before is null ? string.Empty : JsonSerializer.Serialize(before),
            AfterJson = after is null ? string.Empty : JsonSerializer.Serialize(after),
        };
        await context.SegmentAuditEvents.InsertOneAsync(audit, cancellationToken: cancellationToken);
    }

    private static Triad.Io.Domain.Accounts.SegmentDefinition CloneSegment(Triad.Io.Domain.Accounts.SegmentDefinition source)
    {
        return new Triad.Io.Domain.Accounts.SegmentDefinition
        {
            Id = source.Id,
            Code = source.Code,
            Name = source.Name,
            Description = source.Description,
            IsActive = source.IsActive,
            IsDefault = source.IsDefault,
            MatrixVersion = source.MatrixVersion,
            EnabledFeatures = [.. source.EnabledFeatures],
        };
    }
}


