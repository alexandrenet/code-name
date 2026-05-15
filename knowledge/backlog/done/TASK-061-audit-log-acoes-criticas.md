---
id: TASK-061
title: Audit log de ações críticas
status: done
agent: backend-dev
priority: medium
phase: 10
created: 2026-05-12
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Registrar um log auditável de ações sensíveis realizadas por usuários (login, convite, exportação,
alteração de branding, mudança de permissão) na coleção `audit_logs`. Administradores podem
consultar o histórico via API.

## Backend

### Entidade `AuditLog`
Coleção: `audit_logs`

```csharp
public class AuditLog
{
    public string Id { get; set; }
    public string TenantPrefix { get; set; }
    public string UserId { get; set; }
    public string Action { get; set; }       // ex: "user.login", "data.export", "branding.change"
    public string IpAddress { get; set; }
    public DateTime Timestamp { get; set; }
    public Dictionary<string, object> Details { get; set; }  // contexto adicional
}
```

Índice TTL de 365 dias em `Timestamp`. Índice composto em `(TenantPrefix, Timestamp DESC)`.

### Serviço `AuditLogService`

```csharp
public interface IAuditLogService
{
    Task RecordAsync(string action, string userId, string tenantPrefix,
                     string ipAddress, Dictionary<string, object> details = null);
    Task<List<AuditLog>> GetRecentAsync(string tenantPrefix, int limit = 100);
}
```

Registrado como `Scoped` no DI.

### Endpoint `GET /api/audit`
- Requer `[Authorize(Roles = "Admin")]`
- Query param: `?limit=100` (máximo 500)
- Retorna lista de `AuditLogDto` (sem campos internos do MongoDB)
- Ordena por `Timestamp DESC`

### Pontos de injeção

Injetar `IAuditLogService` e chamar `RecordAsync` em:

| Controlador / Serviço | Ação registrada |
|---|---|
| `AuthController.Login` (sucesso) | `user.login` |
| `AuthController.Login` (falha) | `user.login_failed` |
| `AccountController.InviteUser` | `user.invite` |
| `ExportService.ExportTenantDataAsync` | `data.export` |
| `AccountController.UpdateBranding` | `branding.change` |
| `AccountController.UpdateUserRole` | `permission.change` |

O IP deve ser lido de `HttpContext.Connection.RemoteIpAddress` ou header `X-Forwarded-For`.

## Critérios de aceite

- [ ] Coleção `audit_logs` com índice TTL de 365d em `Timestamp`
- [ ] Índice composto `(TenantPrefix, Timestamp DESC)` criado no `MongoIndexInitializer`
- [ ] `AuditLogService` registrado como Scoped
- [ ] `GET /api/audit?limit=N` retorna logs apenas do tenant autenticado
- [ ] Somente Admin acessa o endpoint (403 para roles menores)
- [ ] Eventos registrados: login, login_failed, invite, export, branding.change, permission.change
- [ ] IP Address capturado corretamente (incluindo proxy via X-Forwarded-For)
- [ ] Campo `Details` armazena contexto relevante por tipo de ação

## Dependências

- TASK-029 (AccountController/InviteUser), TASK-059 (ExportService)
- TASK-026 (MongoIndexInitializer para novos índices)
