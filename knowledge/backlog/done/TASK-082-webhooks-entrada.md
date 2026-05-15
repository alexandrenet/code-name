---
id: TASK-082
title: Webhooks de entrada (inbound webhooks)
status: done
agent: backend-dev
priority: low
phase: 14
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Receber dados de sistemas externos via webhooks de entrada. Cada tenant tem uma URL única de webhook de entrada que pode receber dados e criar contatos/leads automaticamente.

## Backend

- `InboundWebhook` entity: `{ Id, AccountId, WebhookKey (único), Name, MappingConfig, IsActive, CreatedAt }`
- `WebhookKey` = UUID gerado na criação — URL pública: `POST /api/webhooks/inbound/{webhookKey}`
- `GET/POST/DELETE /api/webhooks/inbound` — CRUD de configurações (Admin only)
- `MappingConfig` JSON: `{ "nameField": "name", "emailField": "email", "phoneField": "phone" }` — mapeamento de campos do payload para Contact
- `InboundWebhookProcessor`: ao receber payload, aplica mapeamento, cria Contact no tenant correspondente
- `POST /api/webhooks/inbound/{webhookKey}` — [AllowAnonymous] — processa e cria contato, retorna `{ received: true }`
- Valida que InboundWebhook.IsActive antes de processar

## Frontend (TenantAdminPage.razor)

- Nova tab "Webhooks de Entrada" em TenantAdminPage
- Lista de webhooks com URL copiável, nome, status ativo/inativo
- Botão "Criar novo" abre dialog com campo nome e seletor de mapeamento

## Critérios de aceite

- [x] URL pública única por webhook key
- [x] Payload mapeado e Contact criado automaticamente
- [x] CRUD de configurações de inbound webhook
- [x] Tab em TenantAdminPage
- [x] IsActive validado antes de processar

## Dependências

- TASK-021 (CRM contacts backend)
- TASK-065 (módulo de administração do tenant)
