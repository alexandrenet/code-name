---
id: TASK-073
title: Log de atividade do usuário (user activity feed)
status: done
agent: fullstack
priority: low
phase: 12
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Exibir um feed de atividades recentes do usuário logado: contatos criados, deals movidos, pedidos criados, etc. Visível no dashboard home.

## Backend

- Usar coleção `audit_logs` existente (TASK-061) com filtro `UserId == currentUserId`
- `GET /api/users/me/activity?limit=20` — [Authorize] — retorna últimas N ações do usuário com Timestamp, Action, Details
- Adicionar entradas de audit log em mais pontos: deal.created, contact.created, order.created

## Frontend

- `ActivityFeedWidget.razor` em `Components/Shared/`
- Exibido no dashboard home como um card lateral
- Lista de items com ícone por tipo de ação, texto descritivo, tempo relativo ("há 5 minutos")
- MudTimeline component do MudBlazor

## Critérios de aceite

- [ ] GET /api/users/me/activity funcional
- [ ] Audit log expandido para cobrir mais ações
- [ ] ActivityFeedWidget com MudTimeline
- [ ] Integrado no dashboard home

## Dependências

- TASK-061 (audit_logs)
