using Triad.Io.Api.Contracts;
using Triad.Io.Api.Extensions;
using Triad.Io.Api.Infrastructure.Mongo;
using Triad.Io.Api.Services;
using Triad.Io.Domain.Runtime;
using Triad.Io.Domain.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Triad.Io.Api.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.TenantAdmin) + "," + nameof(UserRole.PlatformAdmin))]
[Route("api/runtime")]
public sealed class RuntimeController(
    MongoContext context,
    ArtifactNamingService artifactNamingService,
    IWebHostEnvironment environment) : ControllerBase
{
    [HttpPost("artifacts")]
    public async Task<ActionResult> CreateArtifact([FromBody] CreateArtifactRequest request, CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        var tenantPrefix = User.GetTenantPrefix();
        if (string.IsNullOrWhiteSpace(tenantId) || string.IsNullOrWhiteSpace(tenantPrefix))
        {
            return Unauthorized();
        }

        var fileName = artifactNamingService.BuildFileName(tenantPrefix, request.Type, request.Name);
        var artifact = new GeneratedArtifact
        {
            AccountId = tenantId,
            TenantPrefix = tenantPrefix,
            Type = request.Type,
            Name = request.Name,
            FileName = fileName,
            RelativeDirectory = $"runtime/tenants/{tenantPrefix}",
            Content = request.Content
        };

        var rootDirectory = Path.Combine(environment.ContentRootPath, "runtime", "tenants", tenantPrefix);
        Directory.CreateDirectory(rootDirectory);
        var extension = request.Type == GeneratedArtifactType.Class ? "cs" : "txt";
        var fullPath = Path.Combine(rootDirectory, $"{fileName}.{extension}");
        await System.IO.File.WriteAllTextAsync(fullPath, request.Content, cancellationToken);

        await context.GetTenantGeneratedArtifacts(tenantPrefix).InsertOneAsync(artifact, cancellationToken: cancellationToken);

        return Ok(new
        {
            artifact.Id,
            artifact.FileName,
            artifact.RelativeDirectory
        });
    }
}

