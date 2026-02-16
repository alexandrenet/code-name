using Triad.Io.Api.Options;
using Triad.Io.Domain.Agents;
using Triad.Io.Domain.Onboarding;
using Triad.Io.Domain.Plans;
using Triad.Io.Domain.Runtime;
using Triad.Io.Domain.Security;
using Triad.Io.Domain.Tenants;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Triad.Io.Api.Infrastructure.Mongo;

public sealed class MongoContext
{
    private readonly IMongoDatabase _database;

    public MongoContext(IOptions<MongoOptions> options)
    {
        var settings = options.Value;
        var client = new MongoClient(settings.ConnectionString);
        _database = client.GetDatabase(settings.DatabaseName);
    }

    public IMongoCollection<Tenant> Tenants => _database.GetCollection<Tenant>("tenants");
    public IMongoCollection<UserAccount> Users => _database.GetCollection<UserAccount>("users");
    public IMongoCollection<PermissionProfile> PermissionProfiles => _database.GetCollection<PermissionProfile>("permission_profiles");
    public IMongoCollection<SubscriptionPlan> Plans => _database.GetCollection<SubscriptionPlan>("plans");
    public IMongoCollection<TenantSubscription> TenantSubscriptions => _database.GetCollection<TenantSubscription>("tenant_subscriptions");
    public IMongoCollection<AiAgent> Agents => _database.GetCollection<AiAgent>("agents");
    public IMongoCollection<OnboardingAgreement> OnboardingAgreements => _database.GetCollection<OnboardingAgreement>("onboarding_agreements");

    public IMongoCollection<GeneratedArtifact> GetTenantGeneratedArtifacts(string tenantPrefix)
    {
        var collectionName = $"{tenantPrefix}-collection-generated-artifacts";
        return _database.GetCollection<GeneratedArtifact>(collectionName);
    }
}

