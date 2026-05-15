---
id: TASK-030
title: Audit log e histórico de ações
status: done
agent: backend-dev
priority: medium
phase: 3
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Implementar registro automático de auditoria para todas as mutações do módulo CRM, com endpoint paginado para consulta do histórico e TTL de 365 dias no MongoDB.

## Backend (somente)

### Entidade `AuditLog` (`src/Triad.Io.Domain/Security/AuditLog.cs`)

```
Id              string (GUID)
AccountId       string
TenantPrefix    string
UserId          string
UserEmail       string
Action          string   ex: "contact.created", "deal.stage_moved", "company.deleted"
EntityType      string   ex: "Contact", "CrmDeal", "CrmCompany"
EntityId        string?
OldValues       BsonDocument?
NewValues       BsonDocument?
IpAddress       string?
CreatedAtUtc    DateTime
```

### Serviço `AuditLogService` (`src/Triad.Io.Api/Services/AuditLogService.cs`)

```csharp
public interface IAuditLogService
{
    Task LogAsync(AuditLogEntry entry);
    Task<PagedResult<AuditLog>> GetRecentAsync(TenantContext ctx, int page, int pageSize);
}
```

`LogAsync` é fire-and-forget tolerante a falha — usar try/catch interno, nunca propagar exceção para o caller.

### Middleware de logging automático

Criar `AuditLogMiddleware` ou `ActionFilter` que intercepta chamadas POST/PUT/DELETE em `CrmController`:
- Após resposta bem-sucedida (2xx), escreve entrada de audit
- Extrai `UserId` e `UserEmail` de `HttpContext.User.Claims`
- Extrai `IpAddress` de `HttpContext.Connection.RemoteIpAddress`
- `Action` formatado como `"{entityType}.{verb}"` (ex: `contact.created`, `deal.updated`)
- `EntityId` extraído do route value `{id}` quando presente
- Para PUT: captura body antes e depois (ou registra apenas NewValues)

Registrar o middleware/filter no `Program.cs` com escopo correto.

### Endpoint

**GET /api/account/audit-log** (requer autenticação)

Query params: `?page=1&pageSize=25`

- Plano Basic: retorna apenas últimos 30 dias (`CreatedAtUtc >= now - 30d`)
- Plano Pro/Enterprise: retorna histórico completo dentro do TTL (365 dias)
- Aplica `[RequiresPlan("pro")]` somente para acesso além de 30 dias — detectar via query param `?full=true`
- Alternativa mais simples: aplicar filtro de 30 dias no service baseado no plano, sem attribute no endpoint

Resposta:
```json
{
  "items": [
    {
      "id": "...",
      "action": "contact.created",
      "entityType": "Contact",
      "entityId": "...",
      "userEmail": "admin@tenant.com",
      "ipAddress": "...",
      "createdAtUtc": "2026-05-12T10:00:00Z"
    }
  ],
  "page": 1,
  "pageSize": 25,
  "totalCount": 142
}
```

### MongoDB

Coleção: `audit_logs`

Indexes:
1. `(AccountId ASC, TenantPrefix ASC, CreatedAtUtc DESC)` — queries paginadas
2. `(AccountId ASC, TenantPrefix ASC, EntityType ASC, EntityId ASC)` — histórico por entidade
3. TTL index: `CreatedAtUtc` com `expireAfterSeconds: 31536000` (365 dias)

Adicionar `IMongoCollection<AuditLog> AuditLogs` ao `MongoContext`.

### Registro no DI

```csharp
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
```

Registrar middleware/filter no pipeline após autenticação.

## Critérios de aceite

- [ ] Entidade `AuditLog` criada em `Triad.Io.Domain/Security/`
- [ ] `IAuditLogService` e `AuditLogService` implementados
- [ ] `LogAsync` nunca lança exceção para o caller (try/catch interno)
- [ ] Middleware/filter cria entradas de audit para POST/PUT/DELETE em CrmController
- [ ] Campos `UserId`, `UserEmail`, `IpAddress` populados corretamente
- [ ] Endpoint `GET /api/account/audit-log` retorna resultado paginado
- [ ] Plano Basic limitado a últimos 30 dias, Pro/Enterprise sem restrição de data
- [ ] 3 indexes criados incluindo TTL de 365 dias
- [ ] `MongoContext` atualizado com `AuditLogs` collection

## Dependências

- TASK-021 (CrmController deve existir)
- TASK-025 (`[RequiresPlan]` attribute disponível)
- TASK-026 (padrão de MongoIndexInitializer)
