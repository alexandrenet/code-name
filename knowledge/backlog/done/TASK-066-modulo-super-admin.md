---
id: TASK-066
title: Módulo de administração geral da plataforma (Super Admin)
status: done
agent: fullstack
priority: high
phase: 10
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Painel de super administração da plataforma SaaS acessível em `/superadmin`. Gerencia tenants, feature toggles, configurações globais e anúncios/banners.

## Backend

- Nova role `SuperAdmin` no enum `UserRole`
- Claim `super_admin: true` adicionado ao JWT quando `user.Role == SuperAdmin`
- Middleware `SuperAdminMiddleware` que bloqueia acesso às rotas `/api/superadmin/*` para quem não tem a claim
- `GET /api/superadmin/tenants` — lista todos os Accounts com stats: plano, total usuários, data criação, status (ativo/suspenso)
- `POST /api/superadmin/tenants/{id}/suspend` e `/activate` — altera `Account.IsActive`
- `GET/POST/PUT/DELETE /api/superadmin/feature-flags` — CRUD de feature flags. Entity `FeatureFlag { Id, Key, Description, EnabledGlobally, EnabledForAccountIds[], DisabledForAccountIds[] }` em collection `feature_flags`
- `GET/POST/PUT/DELETE /api/superadmin/ads/banners` — CRUD de banners. Entity `AdBanner { Id, Title, ImageUrl, LinkUrl, Position (Top|Sidebar), IsActive, TargetPlanCodes[] }` em collection `ad_banners`
- `GET /api/ads/banners` — endpoint público (sem auth) ou autenticado que retorna banners ativos para o plano do tenant atual

## Frontend

- App separada ou páginas fora do /dashboard. Rota `/superadmin` com layout próprio `SuperAdminLayout.razor`
- Páginas: Dashboard (stats gerais), Tenants (MudDataGrid com ações suspend/activate), Feature Flags (CRUD simples), Banners (CRUD com preview)
- Guard: redireciona para / se não tiver claim super_admin

## Critérios de aceite

- [x] Role SuperAdmin e claim no JWT
- [x] Middleware protege /api/superadmin/*
- [x] CRUD de feature flags
- [x] CRUD de banners com campos: título, imageUrl, linkUrl, posição, ativo, planos alvo
- [x] GET /api/ads/banners retorna apenas banners ativos para o plano do tenant
- [x] SuperAdmin layout e páginas em /superadmin

## Dependências

- TASK-065
