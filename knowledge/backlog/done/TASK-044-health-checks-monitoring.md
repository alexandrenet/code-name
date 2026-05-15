---
id: TASK-044
title: Health checks e monitoring endpoints
status: done
agent: backend-dev
priority: medium
phase: 6
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Expor endpoints de health check no `Triad.Io.Api` para monitoramento de infraestrutura e probes de liveness/readiness em ambientes Docker e Kubernetes. Verifica MongoDB, SMTP e uso de memória.

## Backend

### Dependência NuGet

`Microsoft.AspNetCore.Diagnostics.HealthChecks` está incluído no ASP.NET Core. Para checks customizados, adicionar ao `.csproj`:

```xml
<PackageReference Include="AspNetCore.HealthChecks.MongoDb" Version="8.*" />
```

O check de SMTP e memória são implementados customizados (sem pacote extra).

### Registros de health checks em `Program.cs`

```csharp
builder.Services.AddHealthChecks()
    .AddMongoDb(
        mongodbConnectionString: builder.Configuration["MongoDB:ConnectionString"]!,
        name: "mongodb",
        failureStatus: HealthStatus.Unhealthy,
        tags: new[] { "db", "mongo" })
    .AddCheck<SmtpHealthCheck>("smtp",
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "smtp" })
    .AddCheck<MemoryHealthCheck>("memory",
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "memory" });
```

### `SmtpHealthCheck` (implementação customizada)

`src/Triad.Io.Api/Infrastructure/HealthChecks/SmtpHealthCheck.cs`:

```csharp
public class SmtpHealthCheck : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken ct)
    {
        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync(_smtpHost, _smtpPort, ct);
            return HealthCheckResult.Healthy("SMTP reachable");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Degraded($"SMTP unreachable: {ex.Message}");
        }
    }
}
```

Ler host/port do `IConfiguration` (`Smtp:Host`, `Smtp:Port`). Retornar `Degraded` (não `Unhealthy`) — SMTP indisponível não deve tornar o serviço inteiro unhealthy.

### `MemoryHealthCheck` (implementação customizada)

`src/Triad.Io.Api/Infrastructure/HealthChecks/MemoryHealthCheck.cs`:

```csharp
public class MemoryHealthCheck : IHealthCheck
{
    private const long ThresholdBytes = 512L * 1024 * 1024; // 512 MB

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken ct)
    {
        var allocated = GC.GetTotalMemory(forceFullCollection: false);
        var data = new Dictionary<string, object>
        {
            { "allocatedMb", allocated / 1024 / 1024 },
            { "thresholdMb", ThresholdBytes / 1024 / 1024 }
        };

        return Task.FromResult(allocated < ThresholdBytes
            ? HealthCheckResult.Healthy("Memory within threshold", data)
            : HealthCheckResult.Degraded($"Memory above threshold: {allocated / 1024 / 1024} MB", null, data));
    }
}
```

### Endpoints `GET /health` e `GET /health/ready`

Mapear no pipeline em `Program.cs`:

```csharp
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("db"),
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description
            })
        });
        await context.Response.WriteAsync(result);
    }
});
```

`GET /health` — todos os checks, resposta completa com detalhes.
`GET /health/ready` — apenas checks com tag `"db"` (liveness probe mínimo).

Ambos públicos (sem `[Authorize]`). Adicionar a lista de rotas públicas no Swagger se configurado.

**Resposta de `GET /health` em estado saudável (HTTP 200):**
```json
{
  "status": "Healthy",
  "checks": [
    { "name": "mongodb", "status": "Healthy", "description": null },
    { "name": "smtp", "status": "Healthy", "description": "SMTP reachable" },
    { "name": "memory", "status": "Healthy", "description": "Memory within threshold" }
  ]
}
```

**HTTP 503** quando status for `Unhealthy` ou `Degraded`.

### `HEALTHCHECK` no Dockerfile

Adicionar ao `src/Triad.Io.Api/Dockerfile`:

```dockerfile
HEALTHCHECK --interval=30s --timeout=10s --start-period=15s --retries=3 \
  CMD curl -f http://localhost:8080/health/ready || exit 1
```

### Swagger

Se `app.UseSwagger()` estiver configurado, adicionar os dois endpoints de health na lista de rotas documentadas ou excluir explicitamente do auth requirement (já são públicos por não ter `[Authorize]`).

## Critérios de aceite

- [ ] `AspNetCore.HealthChecks.MongoDb` adicionado ao `.csproj`
- [ ] `AddHealthChecks()` configurado com 3 checks: mongodb, smtp, memory
- [ ] `SmtpHealthCheck` implementado — retorna `Degraded` (não `Unhealthy`) em falha
- [ ] `MemoryHealthCheck` implementado — threshold de 512 MB, retorna `Degraded` acima
- [ ] `GET /health` retorna JSON completo com status e checks (HTTP 200 ou 503)
- [ ] `GET /health/ready` retorna apenas check `"db"` (liveness probe mínimo)
- [ ] Ambos os endpoints são públicos (sem auth)
- [ ] `HEALTHCHECK` adicionado ao `Dockerfile` da API
- [ ] MongoDB unhealthy resulta em status 503 no `/health`
- [ ] SMTP/memory degraded resulta em 503 no `/health` mas não bloqueia `/health/ready`

## Dependências

- `knowledge/conventions/backend.md`
- `src/Triad.Io.Api/Dockerfile` deve existir (TASK-007)
