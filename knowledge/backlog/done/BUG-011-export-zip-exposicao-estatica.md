---
id: BUG-011
title: Exportacao ZIP do tenant fica exposta como arquivo estatico
status: done
type: bug
agent: backend-dev
priority: high
phase: 18
created: 2026-05-14
updated: 2026-05-15
related_task: TASK-059
---

## Problema

Os arquivos de exportacao sao servidos por static files antes da autenticao, o que deixa o ZIP acessivel por URL direta se alguem souber o `jobId`.

## Impacto

Uma exportacao contendo dados do tenant pode ficar acessivel fora do fluxo esperado de autorizacao.

## Critérios de aceite

- [x] Exportacoes nao ficam publicamente acessiveis por path estatico
- [x] O download exige autorizacao e valida o tenant correto
- [x] O fluxo continua funcionando para jobs concluidos
- [x] A seguranca fica alinhada ao isolamento multi-tenant

## Contexto

- `src/Triad.Io.Api/Program.cs`
- `src/Triad.Io.Api/Services/ExportJobService.cs`
- `src/Triad.Io.Api/Services/PdfExportService.cs`

## Log de implementacao

Owner: backend-dev
Progress:
- API bloqueia `/exports/*` com 404 antes de `UseStaticFiles()` (ver `src/Triad.Io.Api/Program.cs`).
- Download e status passam por controller autenticado e validam `accountId` no job (`ExportJobService.GetJobAsync` / `OpenDownloadAsync`).
- Testes garantem o comportamento:
  - `ExportSecurityTests.StaticExportsPath_Returns404_EvenWhenFileExistsUnderWebRoot`
  - `ExportSecurityTests.ExportStatus_WithoutAuthentication_Returns401`

Next: manter testes e nao reintroduzir static files em `/exports`.

## Revisao

