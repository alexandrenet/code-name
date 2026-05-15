---
id: TASK-025
title: CRM — Enforcement de limites de plano por tenant
status: done
agent: backend-dev
priority: high
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-12
---

## Objetivo

Implementar o mecanismo de enforcement dos limites de plano (Basic/Pro/Enterprise) para o módulo CRM. Garantir que limites de contatos e usuários sejam verificados em tempo real com base na assinatura ativa do tenant, e que respostas de limite atingido sejam padronizadas em toda a API.

## Contexto técnico

### Serviço central: `PlanLimitService`

Criar `src/Triad.Io.Api/Services/PlanLimitService.cs`:

```csharp
public interface IPlanLimitService
{
    Task<PlanLimits> GetLimitsAsync(string accountId);
    Task<bool> CanAddContactAsync(string accountId, string tenantPrefix);
    Task<bool> CanAddUserAsync(string accountId, string tenantPrefix);
}

public record PlanLimits(
    string PlanName,           // "Basic" | "Pro" | "Enterprise"
    int MaxContacts,           // 500 Basic, int.MaxValue outros
    int MaxUsers,              // 3 Basic, int.MaxValue outros
    bool HasPipeline,
    bool HasAdvancedErp,
    bool HasAiConfig
);
```

**Lógica**:
1. Buscar `AccountPlanSubscription` ativa (já existe na coleção `account_plan_subscriptions`)
2. Resolver `SubscriptionPlan` pelo `PlanId` (coleção `plans`)
3. Mapear features do plano para `PlanLimits`
4. Cache em memória por 5 minutos (usar `IMemoryCache`) — evitar query a cada request

### Constantes de limite por plano

```csharp
public static class PlanConstants
{
    public static readonly Dictionary<string, PlanLimits> Limits = new()
    {
        ["basic"] = new PlanLimits("Basic", 500, 3, false, false, false),
        ["pro"]   = new PlanLimits("Pro", int.MaxValue, int.MaxValue, true, true, false),
        ["enterprise"] = new PlanLimits("Enterprise", int.MaxValue, int.MaxValue, true, true, true)
    };
}
```

O mapeamento é feito pelo `SubscriptionPlan.Name` (lowercase). Criar em `src/Triad.Io.Api/Options/PlanConstants.cs`.

### Resposta padronizada de limite atingido

Criar `PlanLimitExceededException` e um `ExceptionHandlerMiddleware` (ou filter) que intercepta e retorna:

```json
HTTP 402 Payment Required
{
  "error": "plan_limit_exceeded",
  "limitType": "contacts",        // "contacts" | "users" | "feature"
  "currentValue": 500,
  "maxAllowed": 500,
  "upgradeRequired": "pro",       // plano mínimo para desbloquear
  "upgradeUrl": "/billing/upgrade"
}
```

### Header de resposta para features bloqueadas

Para endpoints de features não disponíveis no plano (ex: pipeline no Basic), adicionar filter attribute `[RequiresPlan("pro")]`:

```
HTTP 403 Forbidden
X-Upgrade-Required: pro
{
  "error": "feature_not_available",
  "feature": "pipeline",
  "upgradeRequired": "pro"
}
```

### Integração nos services existentes

Após implementar `PlanLimitService`, injetá-lo em:
- `CrmContactService.CreateAsync` → verificar `CanAddContactAsync` antes de inserir
- (Fase 2) Convite de usuário → verificar `CanAddUserAsync`

### Registro no DI

```csharp
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IPlanLimitService, PlanLimitService>();
```

## Critérios de aceite

- [x] `IPlanLimitService` e `PlanLimitService` implementados
- [x] `PlanConstants` com limites dos 3 planos definidos
- [x] `PlanLimitService` usa `IMemoryCache` com TTL de 5 minutos
- [x] `PlanLimitExceededException` criada e capturada com resposta HTTP 402 padronizada
- [x] `[RequiresPlan("pro")]` attribute implementado com resposta HTTP 403 + header
- [x] `CrmContactService.CreateAsync` usa `PlanLimitService` para bloquear no Basic quando >= 500
- [x] Registro correto no DI em `Program.cs`
- [x] Tenant com plano expirado (sem assinatura ativa) é tratado como "Basic" (comportamento defensivo)

## Contexto

- Depende de: TASK-021 (`CrmContactService` deve existir)
- Coleções existentes: `account_plan_subscriptions`, `plans` (já seedadas)
- Padrão de options/config: `src/Triad.Io.Api/Options/ChatIaOptions.cs`
- Convenções: `knowledge/conventions/backend.md`
