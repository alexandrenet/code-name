using Triad.Io.Api.Security;
using MongoDB.Bson;
using Triad.Io.Domain.Accounts;
using Triad.Io.Domain.Onboarding;
using Triad.Io.Domain.Plans;
using Triad.Io.Domain.Security;
using Microsoft.Extensions.Hosting;
using MongoDB.Driver;

namespace Triad.Io.Api.Infrastructure.Mongo;

public sealed class MongoIndexInitializer(MongoContext context, PasswordHasher passwordHasher) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await context.Accounts.Indexes.CreateOneAsync(
            new CreateIndexModel<Account>(Builders<Account>.IndexKeys.Ascending(x => x.Prefix), new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken);

        await context.Accounts.Indexes.CreateOneAsync(
            new CreateIndexModel<Account>(Builders<Account>.IndexKeys.Combine(
                Builders<Account>.IndexKeys.Ascending(x => x.CountryCode),
                Builders<Account>.IndexKeys.Ascending(x => x.DocumentType),
                Builders<Account>.IndexKeys.Ascending(x => x.DocumentNumber)),
                new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken);

        await context.Users.Indexes.CreateOneAsync(
            new CreateIndexModel<UserAccount>(Builders<UserAccount>.IndexKeys.Ascending(x => x.Email), new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken);

        await context.RegistrationRequests.Indexes.CreateOneAsync(
            new CreateIndexModel<RegistrationRequest>(Builders<RegistrationRequest>.IndexKeys.Combine(
                Builders<RegistrationRequest>.IndexKeys.Ascending(x => x.CountryCode),
                Builders<RegistrationRequest>.IndexKeys.Ascending(x => x.DocumentType),
                Builders<RegistrationRequest>.IndexKeys.Ascending(x => x.DocumentNumber)),
                new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken);

        await context.RegistrationRequests.Indexes.CreateOneAsync(
            new CreateIndexModel<RegistrationRequest>(Builders<RegistrationRequest>.IndexKeys.Ascending(x => x.Email), new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken);

        await context.EmailVerificationCodes.Indexes.CreateOneAsync(
            new CreateIndexModel<EmailVerificationCode>(Builders<EmailVerificationCode>.IndexKeys.Ascending(x => x.ExpiresAtUtc),
                new CreateIndexOptions { ExpireAfter = TimeSpan.Zero }),
            cancellationToken: cancellationToken);

        await context.PasswordResetRequests.Indexes.CreateOneAsync(
            new CreateIndexModel<PasswordResetRequest>(Builders<PasswordResetRequest>.IndexKeys.Ascending(x => x.ExpiresAtUtc),
                new CreateIndexOptions { ExpireAfter = TimeSpan.Zero }),
            cancellationToken: cancellationToken);

        await context.PasswordResetRequests.Indexes.CreateOneAsync(
            new CreateIndexModel<PasswordResetRequest>(Builders<PasswordResetRequest>.IndexKeys.Ascending(x => x.Email)),
            cancellationToken: cancellationToken);

        await context.Plans.Indexes.CreateOneAsync(
            new CreateIndexModel<SubscriptionPlan>(Builders<SubscriptionPlan>.IndexKeys.Ascending(x => x.Name), new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken);

        await context.AccountPlanSubscriptions.Indexes.CreateOneAsync(
            new CreateIndexModel<AccountPlanSubscription>(Builders<AccountPlanSubscription>.IndexKeys.Ascending(x => x.AccountId), new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken);

        await context.AccountPlanSubscriptions.Indexes.CreateOneAsync(
            new CreateIndexModel<AccountPlanSubscription>(Builders<AccountPlanSubscription>.IndexKeys.Combine(
                Builders<AccountPlanSubscription>.IndexKeys.Ascending(x => x.IsActive),
                Builders<AccountPlanSubscription>.IndexKeys.Ascending(x => x.ValidUntilUtc))),
            cancellationToken: cancellationToken);

        await EnsureSeedDataAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task EnsureSeedDataAsync(CancellationToken cancellationToken)
    {
        var usersCollection = context.Users.Database.GetCollection<BsonDocument>("users");
        var legacyCleanupResult = await usersCollection.UpdateManyAsync(
            Builders<BsonDocument>.Filter.Or(
                Builders<BsonDocument>.Filter.Exists("TwoFactorEnabled", true),
                Builders<BsonDocument>.Filter.Exists("TwoFactorSecret", true)),
            Builders<BsonDocument>.Update
                .Unset("TwoFactorEnabled")
                .Unset("TwoFactorSecret"),
            cancellationToken: cancellationToken);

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
                AccountId = "platform",
                TenantPrefix = "platform",
                FullName = "Platform Administrator",
                Email = "admin@triad-io.local",
                PreferredCulture = "en",
                PreferredRegionCode = "US",
                PasswordHash = passwordHasher.Hash("Admin@1234"),
                Role = UserRole.PlatformAdmin
            }, cancellationToken: cancellationToken);
        }
    }
}
