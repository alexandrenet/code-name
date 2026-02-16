using Triad.Io.Api.Contracts;
using Triad.Io.Api.Infrastructure.Mongo;
using Triad.Io.Api.Security;
using Triad.Io.Api.Services;
using Triad.Io.Domain.Onboarding;
using Triad.Io.Domain.Security;
using Triad.Io.Domain.Tenants;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Triad.Io.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OnboardingController(
    MongoContext context,
    TenantPrefixService prefixService,
    PasswordHasher passwordHasher,
    IWebHostEnvironment environment) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<object>> Register([FromBody] RegisterTenantRequest request, CancellationToken cancellationToken)
    {
        if (!request.AcceptTrialAgreement)
        {
            return BadRequest("Trial agreement acceptance is required.");
        }

        if (request.Password.Length < 8)
        {
            return BadRequest("Password must have at least 8 characters.");
        }

        var email = request.ContactEmail.Trim().ToLowerInvariant();
        var emailExists = await context.Users.Find(x => x.Email == email).AnyAsync(cancellationToken);
        if (emailExists)
        {
            return Conflict("E-mail already in use.");
        }

        string prefix;
        do
        {
            prefix = prefixService.Create(request.BusinessName);
        }
        while (await context.Tenants.Find(x => x.Prefix == prefix).AnyAsync(cancellationToken));

        var tenant = new Tenant
        {
            Prefix = prefix,
            DisplayName = request.BusinessName,
            DocumentNumber = request.DocumentNumber,
            ContactEmail = email,
            IsLegalEntity = request.IsLegalEntity,
            TwoFactorEnabled = request.EnableTwoFactor,
            AcceptedTrialAgreement = true,
            TrialStartUtc = DateTime.UtcNow,
            TrialEndUtc = DateTime.UtcNow.AddDays(30)
        };

        await context.Tenants.InsertOneAsync(tenant, cancellationToken: cancellationToken);

        var agreement = new OnboardingAgreement
        {
            TenantId = tenant.Id,
            TenantPrefix = tenant.Prefix,
            AcceptedByName = request.ContactName,
            AcceptedByEmail = email
        };

        var tenantAdmin = new UserAccount
        {
            TenantId = tenant.Id,
            TenantPrefix = tenant.Prefix,
            FullName = request.ContactName,
            Email = email,
            PasswordHash = passwordHasher.Hash(request.Password),
            TwoFactorEnabled = request.EnableTwoFactor,
            Role = UserRole.TenantAdmin
        };

        await context.OnboardingAgreements.InsertOneAsync(agreement, cancellationToken: cancellationToken);
        await context.Users.InsertOneAsync(tenantAdmin, cancellationToken: cancellationToken);

        var tenantRoot = Path.Combine(environment.ContentRootPath, "runtime", "tenants", tenant.Prefix);
        Directory.CreateDirectory(tenantRoot);

        return Ok(new
        {
            tenant.Id,
            tenant.Prefix,
            tenant.DisplayName,
            tenant.TrialStartUtc,
            tenant.TrialEndUtc
        });
    }
}

