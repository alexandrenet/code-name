using Triad.Io.Api.Options;
using Triad.Io.Domain.Agents;
using Triad.Io.Domain.Accounts;
using Triad.Io.Domain.Onboarding;
using Triad.Io.Domain.Plans;
using Triad.Io.Domain.Runtime;
using Triad.Io.Domain.Security;
using Microsoft.Extensions.Options;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;

namespace Triad.Io.Api.Infrastructure.Mongo;

public sealed class MongoContext
{
    private static bool _mongoConventionsRegistered;
    private readonly IMongoDatabase _database;

    public MongoContext(IOptions<MongoOptions> options)
    {
        if (!_mongoConventionsRegistered)
        {
            var pack = new ConventionPack
            {
                new IgnoreExtraElementsConvention(true)
            };
            ConventionRegistry.Register("triadio-ignore-extra-elements", pack, _ => true);
            _mongoConventionsRegistered = true;
        }

        var settings = options.Value;
        var client = new MongoClient(settings.ConnectionString);
        _database = client.GetDatabase(settings.DatabaseName);
    }

    public IMongoCollection<Account> Accounts => _database.GetCollection<Account>("accounts");
    public IMongoCollection<SegmentDefinition> Segments => _database.GetCollection<SegmentDefinition>("segments");
    public IMongoCollection<AccountProvisioningTemplate> AccountProvisioningTemplates => _database.GetCollection<AccountProvisioningTemplate>("account_provisioning_templates");
    public IMongoCollection<UserAccount> Users => _database.GetCollection<UserAccount>("users");
    public IMongoCollection<PermissionProfile> PermissionProfiles => _database.GetCollection<PermissionProfile>("permission_profiles");
    public IMongoCollection<SubscriptionPlan> Plans => _database.GetCollection<SubscriptionPlan>("plans");
    public IMongoCollection<AccountPlanSubscription> AccountPlanSubscriptions => _database.GetCollection<AccountPlanSubscription>("account_plan_subscriptions");
    public IMongoCollection<AiAgent> Agents => _database.GetCollection<AiAgent>("agents");
    public IMongoCollection<TermAgreement> TermAgreements => _database.GetCollection<TermAgreement>("term_agreements");
    public IMongoCollection<RegistrationRequest> RegistrationRequests => _database.GetCollection<RegistrationRequest>("registration_requests");
    public IMongoCollection<EmailVerificationCode> EmailVerificationCodes => _database.GetCollection<EmailVerificationCode>("email_verification_codes");
    public IMongoCollection<PasswordResetRequest> PasswordResetRequests => _database.GetCollection<PasswordResetRequest>("password_reset_requests");
    public IMongoCollection<SecurityAuditEvent> SecurityAuditEvents => _database.GetCollection<SecurityAuditEvent>("security_audit_events");
    public IMongoCollection<PreviewAuditEvent> PreviewAuditEvents => _database.GetCollection<PreviewAuditEvent>("preview_audit_events");
    public IMongoCollection<SegmentAuditEvent> SegmentAuditEvents => _database.GetCollection<SegmentAuditEvent>("segment_audit_events");

    public IMongoCollection<GeneratedArtifact> GetTenantGeneratedArtifacts(string tenantPrefix)
    {
        var collectionName = $"{tenantPrefix}-collection-generated-artifacts";
        return _database.GetCollection<GeneratedArtifact>(collectionName);
    }
}

