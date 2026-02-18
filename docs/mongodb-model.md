# MongoDB Model

## Shared Collections

- `tenants`
- `users`
- `permission_profiles`
- `plans`
- `tenant_subscriptions`
- `agents`
- `onboarding_agreements`
- `registration_requests`
- `email_verification_codes`

## Tenant Runtime Collections

- `{prefix}-collection-generated-artifacts`

## Indexes

- `tenants.prefix` unique
- `users.email` unique
- `plans.name` unique

## Notes

- Runtime artifacts are split per tenant prefix for isolation.
- Prefix is generated at onboarding and reused across files/classes/collections.
- Persisted artifact metadata includes relative directory and file naming convention.
