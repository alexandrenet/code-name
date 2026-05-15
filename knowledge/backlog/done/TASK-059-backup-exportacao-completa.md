---
id: TASK-059
title: Backup e exportação completa de dados do tenant
status: done
agent: backend-dev
priority: low
phase: 9
created: 2026-05-12
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Permitir que administradores exportem todos os dados do tenant em um único arquivo ZIP
contendo CSVs de todas as coleções. Gerado assincronamente, disponível para download via link.

## Backend

### Endpoint `POST /api/account/export/full`

Requer `[Authorize(Roles = "Admin")]` e `[RequiresPlan("pro")]`.

Inicia geração assíncrona:
1. Cria registro `ExportJob` em MongoDB com status `pending`
2. Inicia `Task.Run` (ou BackgroundService) para gerar o ZIP
3. Retorna 202 Accepted com `{ jobId, estimatedSeconds: 30 }`

### Geração do ZIP

`ExportJobService.GenerateFullExportAsync(jobId, accountId, tenantPrefix)`:
1. Exporta cada coleção como CSV usando CsvHelper (já instalado):
   - contacts.csv, companies.csv, activities.csv, deals.csv
   - products.csv, stock-movements.csv, orders.csv
2. Comprime em ZIP via `System.IO.Compression.ZipArchive`
3. Salva em `wwwroot/exports/{jobId}.zip` (ou configura path via appsettings)
4. Atualiza `ExportJob.Status = "ready"` e `ExportJob.DownloadUrl`

### Endpoint `GET /api/account/export/{jobId}/status`

Retorna: `{ status: "pending|ready|failed", downloadUrl: "..." }`

### Entidade `ExportJob`

```csharp
public class ExportJob
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string AccountId { get; set; } = "";
    public string Status { get; set; } = "pending"; // pending | ready | failed
    public string? DownloadUrl { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }
}
```

TTL index: 24 horas (arquivo deletado após 1 dia).

## Frontend

### Botão em SettingsPage.razor

Adicionar seção "Exportar Dados" em `SettingsPage.razor`:
- Botão "Exportar todos os dados" — chama POST /api/account/export/full
- Após 202: exibe polling de status a cada 5s
- Quando status=ready: exibe link de download
- Loader (MudProgressCircular) durante geração

## Critérios de aceite
- [ ] `POST /api/account/export/full` retorna 202 com jobId
- [ ] ZIP gerado com todos os CSVs
- [ ] Status polling funciona até status=ready
- [ ] Download disponível via link direto
- [ ] TTL de 24h no ExportJob (MongoDB TTL index)
- [ ] Botão e polling em SettingsPage.razor

## Dependências
- Todos os serviços de export CSV (TASK-035, TASK-045)
