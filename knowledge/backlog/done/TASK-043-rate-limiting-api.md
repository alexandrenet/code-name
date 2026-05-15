---
id: TASK-043
title: Rate limiting e proteção de API
status: done
agent: backend-dev
priority: high
phase: 6
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Proteger a API contra abuso e ataques de força bruta aplicando rate limiting por IP (endpoints de autenticação) e por usuário autenticado (endpoints gerais e de exportação). Usa o middleware built-in do .NET sem dependências externas.

## Backend

### Dependência

`Microsoft.AspNetCore.RateLimiting` está incluído no ASP.NET Core 7+. Nenhum pacote NuGet adicional necessário.

### Políticas de rate limiting

Configurar em `Program.cs` via `builder.Services.AddRateLimiter(options => { ... })`:

**Policy `"auth"` — Sliding Window:**
- Janela: 1 minuto
- Limite: 10 requisições
- Chave de partição: endereço IP (`httpContext.Connection.RemoteIpAddress`)
- Aplicada em: todos os endpoints sob `/api/auth/*`
- Finalidade: prevenir brute-force em login, registro e refresh

**Policy `"api"` — Token Bucket:**
- Capacidade do bucket: 100 tokens
- Taxa de reposição: 100 tokens/minuto
- Chave de partição: claim `sub` do JWT (user ID). Fallback para IP se não autenticado
- Aplicada globalmente em todos os endpoints autenticados (exceto `"auth"` e `"export"`)

**Policy `"export"` — Fixed Window:**
- Janela: 1 hora
- Limite: 5 requisições
- Chave de partição: claim `sub` do JWT
- Aplicada em: endpoints `/api/crm/*/export`

### Resposta ao limite excedido

Configurar `options.OnRejected` para retornar:

```csharp
context.HttpContext.Response.StatusCode = 429;
context.HttpContext.Response.Headers.RetryAfter = retryAfter.ToString();
await context.HttpContext.Response.WriteAsJsonAsync(new
{
    error = "Too Many Requests",
    retryAfterSeconds = (int)retryAfter.TotalSeconds
});
```

### Aplicação das políticas nos controllers

```csharp
// AuthController
[EnableRateLimiting("auth")]
public class AuthController : ControllerBase { ... }

// Endpoints de export no CrmController
[EnableRateLimiting("export")]
public IActionResult ExportContacts(...) { ... }

// Global para demais endpoints autenticados — via app.UseRateLimiter com policy default
```

Configurar `options.GlobalLimiter` ou usar `[EnableRateLimiting("api")]` nos controllers relevantes.

### Logging de hits

No callback `OnRejected`, logar via `ILogger`:

```csharp
_logger.LogWarning("Rate limit hit: policy={Policy}, user={UserId}, ip={Ip}",
    context.Lease.MetadataName, userId, ipAddress);
```

### Configuração em `Program.cs`

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.AddSlidingWindowLimiter("auth", opt => { ... });
    options.AddTokenBucketLimiter("api", opt => { ... });
    options.AddFixedWindowLimiter("export", opt => { ... });
    options.OnRejected = async (context, cancellationToken) => { ... };
});

// No pipeline:
app.UseRateLimiter();
```

`UseRateLimiter()` deve ser chamado após `UseRouting()` e antes de `UseAuthorization()`.

## Critérios de aceite

- [ ] `AddRateLimiter` configurado em `Program.cs` com as 3 políticas
- [ ] `app.UseRateLimiter()` no pipeline na posição correta
- [ ] Policy `"auth"` (sliding window 10/min por IP) aplicada em `AuthController`
- [ ] Policy `"api"` (token bucket 100/min por user) aplicada globalmente nos endpoints autenticados
- [ ] Policy `"export"` (fixed window 5/hora por user) aplicada nos endpoints de export
- [ ] Resposta 429 inclui header `Retry-After` com segundos restantes
- [ ] Body da resposta 429 é JSON `{ error, retryAfterSeconds }`
- [ ] Hits de rate limit logados com policy, userId e IP
- [ ] Sem dependências NuGet externas para rate limiting

## Dependências

- TASK-035 (endpoints de export devem existir para aplicar policy `"export"`)
- `knowledge/conventions/backend.md`
