---
id: TASK-081
title: Templates de email customizáveis
status: done
agent: backend-dev
priority: low
phase: 14
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Permitir que admins customizem os templates de email transacional (confirmação de pedido, boas-vindas, convite). Editor simples com variáveis dinâmicas.

## Backend

- `EmailTemplate` entity: `{ Id, AccountId, TemplateKey, SubjectTemplate, BodyTemplate, Variables[], UpdatedAt }`
- Collection `email_templates`
- Templates padrão (seed): `order_confirmed`, `user_invited`, `welcome`
- `GET /api/admin/email-templates` — lista templates do tenant
- `PUT /api/admin/email-templates/{key}` — atualiza subject/body (Admin only)
- `EmailTemplateService` — `GetTemplateAsync(accountId, key)` retorna template customizado ou default; substituição de variáveis com `{{variableName}}` syntax
- Integrar com `SmtpEmailSender`: antes de enviar, buscar template customizado e aplicar variáveis

## Frontend

- `EmailTemplatesPage.razor` em `/dashboard/admin/email-templates`
- Lista de templates com botão Editar
- Dialog de edição com MudTextField para Subject e MudTextField multiline para Body
- Preview das variáveis disponíveis para cada template

## Critérios de aceite

- [x] CRUD de email templates por tenant
- [x] SmtpEmailSender usa template customizado quando disponível
- [x] Substituição de variáveis {{variavel}} funcional
- [x] EmailTemplatesPage com editor

## Dependências

- TASK-047 (SmtpEmailSender)
