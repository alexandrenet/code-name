---
id: TASK-065
title: Módulo de administração do tenant
status: done
agent: fullstack
priority: high
phase: 10
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Painel de administração para owners/admins da empresa (tenant), acessível em `/dashboard/admin`. Centraliza segurança, acessos e parametrizações da conta.

## Backend

- `GET /api/admin/tenant/overview` — resumo: total usuários, plano atual, storage usado
- `GET/PUT /api/admin/tenant/security` — configurações de segurança: `SessionTimeoutMinutes` (default 480), `RequirePasswordChange` (bool), `MinPasswordLength` (int)
- Armazenar `TenantSecuritySettings` embutido no Account entity
- `GET/PUT /api/admin/tenant/custom-types` — tipos personalizados por categoria: ContactTypes (lista de strings), DealStages (lista com nome+cor), ActivityTypes (lista). Armazenar como `TenantCustomTypes` no Account entity.
- Todos os endpoints protegidos com `[Authorize(Roles = "Admin,Owner")]`

## Frontend

- `TenantAdminPage.razor` em `/dashboard/admin` com MudTabs:
  - Tab "Visão Geral": cards com stats da conta (usuários, plano, data de criação)
  - Tab "Segurança": formulário com os settings de segurança, botão salvar
  - Tab "Tipos e Parametrizações": listas editáveis de ContactTypes, DealStages (com color picker), ActivityTypes — adicionar/remover/reordenar
- NavMenu: link "Administração" visível apenas para Admin/Owner, ícone `Icons.Material.Filled.AdminPanelSettings`

## Critérios de aceite

- [x] GET/PUT /api/admin/tenant/security funcional
- [x] GET/PUT /api/admin/tenant/custom-types funcional
- [x] TenantAdminPage com 3 tabs
- [x] Tipos customizados persistem e podem ser usados nos formulários de CRM
- [x] Acesso restrito a Admin/Owner
