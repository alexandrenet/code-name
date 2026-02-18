// Run with mongosh after selecting the target DB.

db.createCollection("accounts");
db.createCollection("users");
db.createCollection("permission_profiles");
db.createCollection("plans");
db.createCollection("account_plan_subscriptions");
db.createCollection("agents");
db.createCollection("term_agreements");
db.createCollection("password_reset_requests");

db.accounts.createIndex({ prefix: 1 }, { unique: true });
db.users.createIndex({ email: 1 }, { unique: true });
db.plans.createIndex({ name: 1 }, { unique: true });
