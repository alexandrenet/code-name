using System.Security.Claims;
using Triad.Io.Api.Infrastructure.Mongo;
using MongoDB.Driver;

namespace Triad.Io.Api.Infrastructure.Security;

public sealed class PreviewTenantMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, MongoContext mongo)
    {
        var previewActive = false;
        var previewAccountId = string.Empty;
        var actorUserId = string.Empty;
        var actorEmail = string.Empty;
        var status = "IGNORED";
        var actionType = "READ";

        try
        {
            if (context.User?.Identity?.IsAuthenticated == true && IsPlatformAdmin(context.User))
            {
                actorUserId = context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                actorEmail = context.User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
                previewAccountId = context.Request.Headers["X-Preview-AccountId"].FirstOrDefault()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(previewAccountId))
                {
                    var account = await mongo.Accounts
                        .Find(a => a.Id == previewAccountId && a.IsActive)
                        .FirstOrDefaultAsync(context.RequestAborted);

                    if (account is not null)
                    {
                        PreviewTenantContext.Set(account.Id, account.Prefix);
                        previewActive = true;
                        status = "ALLOWED";
                        actionType = IsWriteMethod(context.Request.Method) ? "WRITE" : "READ";

                        if (actionType == "WRITE")
                        {
                            status = "BLOCKED_READ_ONLY";
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
                            await context.Response.WriteAsJsonAsync(new { message = "Preview mode is read-only." }, context.RequestAborted);
                            return;
                        }
                    }
                }
            }

            await next(context);
        }
        finally
        {
            if (previewActive)
            {
                await mongo.PreviewAuditEvents.InsertOneAsync(new Triad.Io.Domain.Security.PreviewAuditEvent
                {
                    ActorUserId = actorUserId,
                    ActorEmail = actorEmail,
                    PreviewAccountId = previewAccountId,
                    RequestPath = context.Request.Path.Value ?? string.Empty,
                    HttpMethod = context.Request.Method,
                    ActionType = actionType,
                    Status = status,
                    IpAddress = context.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                }, cancellationToken: context.RequestAborted);
            }
            PreviewTenantContext.Clear();
        }
    }

    private static bool IsPlatformAdmin(ClaimsPrincipal user)
    {
        var role = user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        return string.Equals(role, "PlatformAdmin", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsWriteMethod(string method)
    {
        return HttpMethods.IsPost(method) || HttpMethods.IsPut(method) || HttpMethods.IsPatch(method) || HttpMethods.IsDelete(method);
    }
}
