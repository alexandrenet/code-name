# Architecture

## Bounded Areas

- Identity and Access
- Tenant Onboarding
- Subscription and Billing
- AI Agent Management
- Runtime App Generation

## Request Flow

1. User registers tenant via onboarding endpoint.
2. API generates unique tenant prefix and creates tenant root folder.
3. Tenant admin authenticates using email/password.
4. API returns JWT with tenant and role claims.
5. Logged app sends token on every API call.
6. Runtime artifacts are stored in tenant folder and MongoDB prefixed collection.

## Security Baseline

- Password hashing with PBKDF2.
- JWT signed with symmetric key.
- Role-based authorization on admin/runtime endpoints.
- Trial agreement acceptance required at onboarding.

## Layered Solution

- `API`: transport, auth, orchestration and persistence access.
- `Domain`: business entities and enums.
- `Site`: public marketing and docs portal.
- `Web`: logged user workspace.
