---
id: TASK-080
title: Exportação de relatórios em PDF
status: done
agent: fullstack
priority: medium
phase: 14
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Permitir exportar relatórios (financeiro ERP, produtividade da equipe, funil CRM) como PDF para download.

## Backend

- Instalar `QuestPDF` NuGet (biblioteca de PDF em .NET)
- `PdfExportService` com métodos:
  - `GenerateFinancialReportPdf(FinancialReportDto report, string accountName)` → byte[]
  - `GenerateTeamProductivityPdf(List<TeamMemberProductivityDto> data)` → byte[]
  - `GenerateCrmFunnelPdf(FunnelData data)` → byte[]
- Endpoints:
  - `GET /api/erp/reports/financial/pdf?year=` — retorna PDF como `application/pdf`
  - `GET /api/reports/team-productivity/pdf` — retorna PDF como `application/pdf`
- PDF layout: logo (texto "Triad.Io"), título do relatório, data de geração, tabela de dados, rodapé com nome da empresa

## Frontend

- Botão "Exportar PDF" (MudButton com Icon Download) em `ErpFinancialReportPage.razor` e `TeamProductivityPage.razor`
- `window.open(pdfUrl, '_blank')` via JSInterop ao clicar

## Critérios de aceite

- [x] QuestPDF gera PDF válido com tabela de dados
- [x] Endpoints retornam Content-Type: application/pdf
- [x] Botão PDF em ErpFinancialReportPage e TeamProductivityPage
- [x] PDF contém header com nome da empresa e data

## Dependências

- TASK-071 (relatório financeiro ERP)
- TASK-052 (relatório de produtividade da equipe)
