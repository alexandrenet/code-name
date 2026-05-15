---
id: TASK-067
title: Exibição de banners publicitários no frontend (plano Basic)
status: done
agent: frontend-dev
priority: medium
phase: 10
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Exibir banners cadastrados pelo super admin dentro da aplicação, visíveis apenas para usuários do plano Basic. Pro e Enterprise não veem publicidade.

## Backend

- Nenhum endpoint novo — usar `GET /api/ads/banners` do TASK-066
- O endpoint deve filtrar por `TargetPlanCodes` contendo o plano do tenant

## Frontend

- Componente `AdBanner.razor` em `Components/Shared/`
- Lógica: verificar `AppAuthState.PlanCode == "basic"` antes de carregar
- Se Basic: chama `GET /api/ads/banners`, exibe banners ativos
- Posição Top: MudPaper full-width abaixo do AppBar com imagem clicável (link externo, `target="_blank"`)
- Posição Sidebar: exibido na NavMenu abaixo dos links de navegação
- Fechar banner: botão X que armazena `dismissed_{bannerId}` em localStorage (não exibe de novo na sessão)
- Tracking: ao exibir banner, POST `/api/ads/banners/{id}/impression` (fire-and-forget)
- Injetar `AdBanner position="Top"` e `AdBanner position="Sidebar"` no `MainLayout.razor`

## Critérios de aceite

- [ ] Usuários Pro/Enterprise nunca veem banners (verificado por PlanCode)
- [ ] Usuários Basic veem banners ativos das posições configuradas
- [ ] Clique no banner abre link em nova aba
- [ ] Botão fechar funciona e persiste via localStorage
- [ ] Tracking de impressão disparado silenciosamente

## Dependências

- TASK-066
