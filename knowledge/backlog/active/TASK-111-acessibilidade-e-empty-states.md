---
id: TASK-111
title: Acessibilidade e empty states do dashboard
status: active
agent: frontend-dev
priority: medium
phase: 18
created: 2026-05-14
updated: 2026-05-15
---

## Objetivo

Fechar lacunas de acessibilidade e feedback visual nas telas principais do dashboard e dos modulos administrativos.

## Critérios de aceite

- [ ] Botões por icone recebem rotulos acessiveis consistentes
- [ ] Grids principais mostram empty state quando nao ha dados
- [ ] Rota invalida tem experiencia de erro guiada
- [ ] Navegacao e leitura nao quebram em telas pequenas

## Contexto

- `src/Triad.Io.Web/Components/Routes.razor`
- `src/Triad.Io.Web/Components/Pages/Crm/`
- `src/Triad.Io.Web/Components/Pages/Erp/`
- `src/Triad.Io.Web/Components/Pages/SuperAdmin/`

## Log de implementacao

Owner: frontend-dev
Progress:
- Adicionado componente reutilizavel `WorkspaceEmptyState.razor`
- NotFound guiado em `Routes.razor`
- Empty states e rotulos acessiveis nos grids principais:
  - `Crm/ContactsPage.razor`
  - `Crm/CompaniesPage.razor`
  - `Erp/ProductsPage.razor`
- Empty state por etapa no `Crm/PipelinePage.razor`
- Empty state em `NotificationsPage.razor`

Next: (P11) Revisar acessibilidade e empty states em `SuperAdminTenantsPage.razor` e ajustar labels/focus; validar responsividade mobile nas telas principais.


## Revisao
