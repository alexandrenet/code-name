---
id: BUG-011
title: Exportacao ZIP do tenant fica exposta como arquivo estatico
status: active
type: bug
agent: backend-dev
priority: high
phase: 18
created: 2026-05-14
updated: 2026-05-14
related_task: TASK-059
---

## Problema

Os arquivos de exportacao sao servidos por static files antes da autenticao, o que deixa o ZIP acessivel por URL direta se alguem souber o `jobId`.

## Impacto

Uma exportacao contendo dados do tenant pode ficar acessivel fora do fluxo esperado de autorizacao.

## Critérios de aceite

- [ ] Exportacoes nao ficam publicamente acessiveis por path estatico
- [ ] O download exige autorizacao e valida o tenant correto
- [ ] O fluxo continua funcionando para jobs concluidos
- [ ] A seguranca fica alinhada ao isolamento multi-tenant

## Contexto

- `src/Triad.Io.Api/Program.cs`
- `src/Triad.Io.Api/Services/ExportJobService.cs`
- `src/Triad.Io.Api/Services/PdfExportService.cs`

## Log de implementacao

Owner: backend-dev
Next: (P0) Remover/limitar static file para exports e exigir auth+tenant validation no download; confirmar que nao existe caminho publico por jobId.


## Revisao

