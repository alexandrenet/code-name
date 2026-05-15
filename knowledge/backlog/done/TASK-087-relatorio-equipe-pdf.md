---
id: TASK-087
title: Endpoint PDF para relat√≥rio de produtividade da equipe
status: done
agent: backend-dev
priority: medium
phase: 16
created: 2026-05-13
updated: 2026-05-13
---

## Objetivo

TASK-080 adicionou o bot√£o no frontend que chama `GET /api/reports/team-productivity/pdf`, mas o endpoint do controller n√£o foi implementado. Esta tarefa adiciona o endpoint backend que gera e retorna o PDF.

## Backend

- Criar `TeamReportController` (ou adicionar a controller existente se j√° existir)
- Endpoint: `GET /api/reports/team-productivity/pdf?days={days}` ‚Äî [Authorize, Admin]
- Buscar dados de produtividade da equipe:
  - Lista de `UserAccount` do tenant
  - Contagem de `CrmActivities` por usu√°rio no per√≠odo `days` (default 30)
  - Contagem de deals fechados por usu√°rio via `CrmDeal` collection
- Montar `List<TeamMemberProductivityDto>` e chamar `PdfExportService.GenerateTeamProductivityPdf(data)`
- Retornar `File(bytes, "application/pdf", "team-productivity.pdf")`
- Usar `Task.WhenAll` para consultas paralelas ao MongoDB

## Crit√©rios de aceite

- [ ] `GET /api/reports/team-productivity/pdf` retorna `Content-Type: application/pdf`
- [ ] PDF cont√©m tabela com membro, atividades e deals fechados no per√≠odo
- [ ] Par√¢metro `?days=` opcional (default 30)
- [ ] Apenas Admin/Owner acessa
- [ ] Nenhuma altera√ß√£o de frontend necess√°ria (bot√£o j√° existe)

## Depend√™ncias

- TASK-080 (PdfExportService.GenerateTeamProductivityPdf j√° implementado)
- TASK-052 (relat√≥rio de produtividade da equipe ‚Äî l√≥gica de dados)
- TASK-022 (CRM Activities backend)
## Log de implementaÁ„o

- Implementado endpoint `GET /api/reports/team-productivity/pdf?days=` em `ReportsController`.
- O endpoint usa `PdfExportService.GenerateSimpleTablePdf` e retorna `application/pdf` com o arquivo `team-productivity.pdf`.
- A consulta carrega usu·rios, atividades, deals ganhos e conta em paralelo via `Task.WhenAll`.
- O relatÛrio inclui membro, atividades totais, concluÌdas, tarefas pendentes e deals fechados no perÌodo.
- A autorizaÁ„o foi alinhada aos roles reais do domÌnio: `TenantAdmin`, `PlatformAdmin`, `SuperAdmin`.
- O endpoint JSON `GET /api/reports/team-productivity` passou a incluir `ClosedDeals` mantendo compatibilidade com consumidores existentes.

## Revis„o

APROVADO.

ValidaÁıes executadas:
- `dotnet test Triad.Io.sln` ó 15 testes passando.
- `docker compose up -d --build api web` ó API/Web reconstruÌdos com sucesso.
- `GET http://localhost:5100/health` ó HTTP 200 Healthy.