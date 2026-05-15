---
id: TASK-084
title: Rate limiting na API
status: done
agent: backend-dev
priority: medium
phase: 15
created: 2026-05-13
updated: 2026-05-13
---

## Objetivo

Proteger a API contra abuso e ataques de força bruta adicionando rate limiting nativo do ASP.NET Core, com políticas diferenciadas por tipo de endpoint.

## Backend

Usar `Microsoft.AspNetCore.RateLimiting` (já incluso no .NET 8+, sem NuGet adicional).

### Política global (sliding window)

- 100 requisições por minuto por IP
- Aplicada a todos os endpoints via `app.UseRateLimiter()`

### Políticas por endpoint

| Grupo | Política | Limite |
|---|---|---|
| Auth (login, register, refresh) | `auth` — fixed window | 10 req/min por IP |
| Webhooks inbound | `webhook` — sliding window | 200 req/min por IP |

### Resposta ao exceder limite

- HTTP 429 Too Many Requests
- Header `Retry-After: {segundos}` na resposta
- Body JSON: `{ "error": "Too many requests", "retryAfter": N }`

### Implementação em Program.cs

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.OnRejected = async (context, token) => { /* Retry-After header + JSON body */ };

    // Global sliding window
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
        RateLimitPartition.GetSlidingWindowLimiter(
            ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new SlidingWindowRateLimiterOptions { PermitLimit = 100, Window = TimeSpan.FromMinutes(1), SegmentsPerWindow = 6 }));

    // Auth policy
    options.AddFixedWindowLimiter("auth", o => { o.PermitLimit = 10; o.Window = TimeSpan.FromMinutes(1); });

    // Webhook policy
    options.AddSlidingWindowLimiter("webhook", o => { o.PermitLimit = 200; o.Window = TimeSpan.FromMinutes(1); o.SegmentsPerWindow = 6; });
});

app.UseRateLimiter();
```

- Aplicar `[EnableRateLimiting("auth")]` em `AuthController` (login, register, refresh token)
- Aplicar `[EnableRateLimiting("webhook")]` em endpoint de inbound webhooks

### Nenhum arquivo novo necessário

Todas as alterações ficam em `Program.cs` e nos atributos dos controllers existentes.

## Critérios de aceite

- [ ] Mais de 100 req/min de um mesmo IP retorna 429 globalmente
- [ ] Mais de 10 req/min nos endpoints de auth retorna 429 com header `Retry-After`
- [ ] Endpoints de webhook aceitam até 200 req/min antes de retornar 429
- [ ] Body da resposta 429 é JSON (não HTML)
- [ ] `app.UseRateLimiter()` chamado na ordem correta (antes de `app.MapControllers()`)
