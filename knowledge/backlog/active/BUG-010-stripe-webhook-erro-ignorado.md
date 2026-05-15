---
id: BUG-010
title: Webhook Stripe ignora falha de validacao
status: active
type: bug
agent: backend-dev
priority: medium
phase: 18
created: 2026-05-14
updated: 2026-05-14
related_task: TASK-075
---

## Problema

O service detecta falha de assinatura do webhook Stripe, mas o controller ainda responde `200 OK`.
Isso mascara erro real e pode deixar o sistema aparentemente saudavel quando o evento nao foi validado.

## Impacto

A integracao perde confiabilidade e a observabilidade do billing fica enganosa.

## Critérios de aceite

- [ ] Falhas de validacao retornam status apropriado
- [ ] O fluxo de webhook nao esconde eventos rejeitados
- [ ] Os logs deixam claro o motivo da rejeicao
- [ ] A resposta ao Stripe segue o contrato esperado

## Contexto

- `src/Triad.Io.Api/Services/StripeService.cs`
- `src/Triad.Io.Api/Controllers/BillingController.cs`

## Log de implementacao

Owner: backend-dev
Next: (P1) Ajustar BillingController para retornar o StatusCode do StripeWebhookResult e garantir logs/metricas para eventos rejeitados.


## Revisao

