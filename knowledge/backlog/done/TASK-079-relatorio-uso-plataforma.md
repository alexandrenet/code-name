---
id: TASK-079
title: Relatório de uso da plataforma (super admin analytics)
status: done
agent: backend-dev
priority: medium
phase: 14
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Dashboard analítico para o super admin com métricas de uso da plataforma: tenants ativos, crescimento de usuários, features mais usadas, volume de dados por tenant.

## Backend

- `GET /api/superadmin/analytics/overview` — [SuperAdmin] — retorna:
  - Total tenants, tenants ativos últimos 30 dias (com login recente)
  - Total usuários na plataforma
  - Distribuição de planos (count por Basic/Pro/Enterprise)
  - Top 10 tenants por volume (contacts + orders count)
  - Crescimento mensal de novos tenants (últimos 6 meses)
- `GET /api/superadmin/analytics/features` — uso de features por tenant (quais endpoints são mais chamados)
- Usar agregações MongoDB com `Task.WhenAll` para paralelismo

## Frontend (SuperAdmin)

- `SuperAdminAnalyticsPage.razor` em `/superadmin/analytics`
- Cards KPI: Total Tenants, Usuários Total, Tenants Ativos
- Gráfico de distribuição de planos (MudSimpleTable com porcentagens e MudProgressLinear)
- Tabela top 10 tenants
- Crescimento mensal (MudSimpleTable, 6 meses)
- Link no SuperAdminLayout navmenu

## Critérios de aceite

- [x] GET /api/superadmin/analytics/overview retorna todos os campos
- [x] SuperAdminAnalyticsPage com KPIs e tabelas
- [x] Apenas SuperAdmin acessa
