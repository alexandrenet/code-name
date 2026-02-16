using Triad.Io.Api.Security;
using Triad.Io.Domain.Plans;
using Triad.Io.Domain.Security;
using Microsoft.Extensions.Hosting;
using MongoDB.Driver;

namespace Triad.Io.Api.Infrastructure.Mongo;

public sealed class MongoIndexInitializer(MongoContext context, PasswordHasher passwordHasher) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await context.Tenants.Indexes.CreateOneAsync(
            new CreateIndexModel<Triad.Io.Domain.Tenants.Tenant>(Builders<Triad.Io.Domain.Tenants.Tenant>.IndexKeys.Ascending(x => x.Prefix), new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken);

        await context.Users.Indexes.CreateOneAsync(
            new CreateIndexModel<UserAccount>(Builders<UserAccount>.IndexKeys.Ascending(x => x.Email), new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken);

        await context.Plans.Indexes.CreateOneAsync(
            new CreateIndexModel<SubscriptionPlan>(Builders<SubscriptionPlan>.IndexKeys.Ascending(x => x.Name), new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken);

        await EnsureSeedDataAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task EnsureSeedDataAsync(CancellationToken cancellationToken)
    {
        var basicPlan = await context.Plans.Find(x => x.Name == "Basic").FirstOrDefaultAsync(cancellationToken);
        if (basicPlan is null)
        {
            await context.Plans.InsertManyAsync(
            [
                new SubscriptionPlan { Name = "Basic", MonthlyAmount = 29, EnabledFeatures = ["chat-basic", "limited-agents"] },
                new SubscriptionPlan { Name = "Pro", MonthlyAmount = 99, EnabledFeatures = ["chat-advanced", "agent-management", "runtime-artifacts"] },
                new SubscriptionPlan { Name = "Enterprise", MonthlyAmount = 299, EnabledFeatures = ["all"] }
            ],
            cancellationToken: cancellationToken);
        }

        var platformAdmin = await context.Users.Find(x => x.Role == UserRole.PlatformAdmin).FirstOrDefaultAsync(cancellationToken);
        if (platformAdmin is null)
        {
            await context.Users.InsertOneAsync(new UserAccount
            {
                TenantId = "platform",
                TenantPrefix = "platform",
                FullName = "Platform Administrator",
                Email = "admin@triad-io.local",
                PasswordHash = passwordHasher.Hash("Admin@1234"),
                Role = UserRole.PlatformAdmin,
                TwoFactorEnabled = true
            }, cancellationToken: cancellationToken);
        }
    }
}

