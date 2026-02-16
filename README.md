# AppForge AI

AppForge AI is a multi-tenant .NET web platform where customers build applications with AI assistance.

## Solution Layers

- `CodeName.Api`: secure API with JWT auth, onboarding, plans, admin, agents and runtime artifact APIs.
- `CodeName.Domain`: domain entities and contracts.
- `CodeName.Site`: public portal and product landing page.
- `CodeName.Web`: authenticated system for onboarding, security, plans and chat.

## Core Features (current foundation)

- Public landing page with sections: product, demos, docs, testimonials, pricing and contact.
- Onboarding flow with 30-day trial agreement and tenant prefix generation.
- Login by email/password (minimum 8 characters) and JWT issuance.
- Role model: `PlatformAdmin`, `TenantAdmin`, `TenantUser`.
- Plan lifecycle model and subscription endpoint.
- Admin endpoints for tenants/users and AI agent catalog.
- Agent visibility by plan and default provider set to Gemini.
- Runtime artifact creation with prefixed naming:
  - `{PREFIX}-screen-{name}`
  - `{PREFIX}-class-{name}`
  - `{PREFIX}-collection-{name}`
- MongoDB collection strategy and index initialization on startup.
- Localization resources for `en`, `pt-BR`, `es` in Site and Web.
- Real AI provider integration for Gemini/OpenAI in chat endpoint.

## Tech Stack

- .NET 10
- ASP.NET Core Web API, Razor Pages, MVC
- MongoDB
- JWT Bearer Authentication
- Gemini API and OpenAI API integration (HTTP)

## Security and Secrets

Application secrets are not stored in repository files.

- `src/CodeName.Api/appsettings*.json` now keep `SET_IN_SECRET` placeholders.
- Configure local secrets with .NET user-secrets:

```powershell
dotnet user-secrets set "Jwt:SigningKey" "<long-random-key>" --project src/CodeName.Api
dotnet user-secrets set "Mongo:ConnectionString" "mongodb://localhost:27017" --project src/CodeName.Api
dotnet user-secrets set "AiProviders:Gemini:ApiKey" "<gemini-key>" --project src/CodeName.Api
dotnet user-secrets set "AiProviders:OpenAi:ApiKey" "<openai-key>" --project src/CodeName.Api
```

For production, use environment variables or a secret manager.

## Docker Run

1. Start MongoDB locally on your machine (`mongodb://localhost:27017`).
   Docker containers access it using `host.docker.internal:27017`.
2. Start containers:

```powershell
docker compose up -d --build
```

URLs:
- Site: `http://localhost:5200`
- Web: `http://localhost:5300`
- API: `http://localhost:5100`

Optional keys before `up`:

```powershell
$env:GEMINI_API_KEY = "<gemini-key>"
$env:OPENAI_API_KEY = "<openai-key>"
```

Stop:

```powershell
docker compose down
```

## Local Run

1. Start MongoDB locally (`mongodb://localhost:27017`).
2. Configure user-secrets for API (`Jwt`, `Mongo`, `AiProviders`).
3. Run API:
   - `dotnet run --project src/CodeName.Api`
4. Run portal:
   - `dotnet run --project src/CodeName.Site`
5. Run logged app:
   - `dotnet run --project src/CodeName.Web`

## Default Admin

- E-mail: `admin@codename.local`
- Password: `Admin@1234`

Change immediately for production.

## Git Branch Strategy

- `main`: production-ready releases.
- `develop`: integration branch for ongoing features.

## Next Milestones

- Add robust 2FA provider (TOTP + recovery codes).
- Build full invite users and permission management UI.
- Add automated tests (unit + integration + e2e).
- Add CI/CD pipeline and environment promotion.
