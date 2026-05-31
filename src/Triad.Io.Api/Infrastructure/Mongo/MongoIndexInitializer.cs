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

        await context.Segments.Indexes.CreateOneAsync(
            new CreateIndexModel<SegmentDefinition>(Builders<SegmentDefinition>.IndexKeys.Ascending(x => x.Code), new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken);

        await context.AccountProvisioningTemplates.Indexes.CreateOneAsync(
            new CreateIndexModel<AccountProvisioningTemplate>(Builders<AccountProvisioningTemplate>.IndexKeys.Combine(
                Builders<AccountProvisioningTemplate>.IndexKeys.Ascending(x => x.AccountId),
                Builders<AccountProvisioningTemplate>.IndexKeys.Ascending(x => x.SegmentCode),
                Builders<AccountProvisioningTemplate>.IndexKeys.Ascending(x => x.FeatureKey)),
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

        await context.SecurityAuditEvents.Indexes.CreateOneAsync(
            new CreateIndexModel<SecurityAuditEvent>(Builders<SecurityAuditEvent>.IndexKeys.Combine(
                Builders<SecurityAuditEvent>.IndexKeys.Ascending(x => x.EventType),
                Builders<SecurityAuditEvent>.IndexKeys.Descending(x => x.CreatedAtUtc))),
            cancellationToken: cancellationToken);

        await context.PreviewAuditEvents.Indexes.CreateOneAsync(
            new CreateIndexModel<PreviewAuditEvent>(Builders<PreviewAuditEvent>.IndexKeys.Combine(
                Builders<PreviewAuditEvent>.IndexKeys.Ascending(x => x.PreviewAccountId),
                Builders<PreviewAuditEvent>.IndexKeys.Descending(x => x.CreatedAtUtc))),
            cancellationToken: cancellationToken);

        await context.SegmentAuditEvents.Indexes.CreateOneAsync(
            new CreateIndexModel<SegmentAuditEvent>(Builders<SegmentAuditEvent>.IndexKeys.Combine(
                Builders<SegmentAuditEvent>.IndexKeys.Ascending(x => x.SegmentId),
                Builders<SegmentAuditEvent>.IndexKeys.Descending(x => x.CreatedAtUtc))),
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

        var hasSegments = await context.Segments.Find(Builders<SegmentDefinition>.Filter.Empty).AnyAsync(cancellationToken);
        if (!hasSegments)
        {
            await context.Segments.InsertManyAsync(
            [
                new SegmentDefinition { Code = "services_b2b", Name = "Servicos B2B", Description = "Operacao focada em vendas consultivas para outras empresas.", EnabledFeatures = ["crm.proposals", "crm.contracts", "ai.account_agents"] },
                new SegmentDefinition { Code = "retail", Name = "Varejo", Description = "Gestao comercial com foco em volume, recorrencia e ticket medio.", EnabledFeatures = ["erp.operations", "erp.finance", "data.import_export"] },
                new SegmentDefinition { Code = "industry", Name = "Industria", Description = "Fluxo voltado para producao, compras e distribuicao.", EnabledFeatures = ["erp.operations", "erp.finance", "integrations.google"] },
                new SegmentDefinition { Code = "logistics", Name = "Logistica", Description = "Operacao orientada a entregas, SLA e previsibilidade.", EnabledFeatures = ["erp.operations", "data.import_export", "integrations.webhooks"] },
                new SegmentDefinition { Code = "blank", Name = "Comecar em branco", Description = "Inicia sem pre-configuracoes de segmento.", IsDefault = true, EnabledFeatures = [] }
            ],
            cancellationToken: cancellationToken);
        }
    }
}
