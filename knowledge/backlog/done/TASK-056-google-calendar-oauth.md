---
id: TASK-056
title: IntegraÃ§Ã£o com Google Calendar via OAuth
status: done
agent: backend-dev
priority: low
phase: 9
created: 2026-05-12
updated: 2026-05-14
---

## Objetivo

Permitir que usuÃ¡rios Pro/Enterprise conectem sua conta Google e sincronizem atividades CRM
(meetings e calls) com o Google Calendar. OAuth 2.0 com refresh token persistido.

## Backend

### NuGet
```xml
<PackageReference Include="Google.Apis.Calendar.v3" Version="1.*" />
<PackageReference Include="Google.Apis.Auth" Version="1.*" />
```

### OAuth Flow

`GET /api/integrations/google/auth` â€” retorna URL de autorizaÃ§Ã£o Google OAuth2 com scopes:
`calendar.events.readonly calendar.events`

`GET /api/integrations/google/callback?code=...&state=...` â€” callback:
1. Troca code por access + refresh tokens
2. Persiste refresh token em `UserAccount.GoogleRefreshToken` (novo campo)
3. Redireciona para `/dashboard/settings?google=connected`

### SincronizaÃ§Ã£o

`POST /api/integrations/google/sync` â€” dispara sync manual (Pro/Enterprise):
1. Para cada atividade CRM do usuÃ¡rio com tipo Meeting/Call nÃ£o sincronizada ainda
2. Cria evento no Google Calendar via `CalendarService`
3. Persiste `GoogleEventId` na atividade CRM

`DELETE /api/integrations/google/disconnect` â€” revoga tokens:
1. Remove `GoogleRefreshToken` de `UserAccount`
2. NÃ£o precisa revogar no Google (best-effort)

## CritÃ©rios de aceite
- [ ] OAuth URL gerada corretamente com scopes
- [ ] Callback salva refresh token no usuÃ¡rio
- [ ] Sync cria eventos no Google Calendar para meetings/calls
- [ ] Disconnect limpa os tokens
- [ ] [RequiresPlan("pro")] em sync e disconnect

## DependÃªncias
- TASK-022 (CrmActivity), TASK-025 ([RequiresPlan])

## Delegação

Delegado pelo @pm para @backend-dev em 2026-05-13. Execução autônoma conforme knowledge/conventions/agents.md.
## Entrega

- Conexao OAuth com Google Calendar adicionada em `GET /api/integrations/google/auth` e `GET /api/integrations/google/callback`.
- Refresh token persistido em `UserAccount.GoogleRefreshToken`.
- Sincronizacao manual implementada em `POST /api/integrations/google/sync`.
- Desconexao implementada em `DELETE /api/integrations/google/disconnect`.
- `GoogleEventId` adicionado em `CrmActivity` para evitar duplicar eventos.
- Tela de settings recebeu painel para conectar, sincronizar e desconectar Google Calendar.
- `dotnet build Triad.Io.sln` e `dotnet test Triad.Io.sln --no-build` executados com sucesso.
- Docker da API e do web reconstruido com sucesso; `api` voltou a `healthy` e `/health/ready` respondeu `200`.