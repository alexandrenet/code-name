// Run with mongosh after selecting the target DB.

db.createCollection("tenants");
db.createCollection("users");
db.createCollection("permission_profiles");
db.createCollection("plans");
db.createCollection("tenant_subscriptions");
db.createCollection("agents");
db.createCollection("onboarding_agreements");

db.tenants.createIndex({ prefix: 1 }, { unique: true });
db.users.createIndex({ email: 1 }, { unique: true });
db.plans.createIndex({ name: 1 }, { unique: true });
