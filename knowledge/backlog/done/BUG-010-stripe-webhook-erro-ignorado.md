---
id: BUG-010
title: Webhook Stripe ignora falha de validacao
status: done
type: bug
agent: backend-dev
priority: medium
phase: 18
created: 2026-05-14
updated: 2026-05-15
related_task: TASK-075
---

## Problema

O service detecta falha de assinatura do webhook Stripe, mas o controller ainda responde `200 OK`.
Isso mascara erro real e pode deixar o sistema aparentemente saudavel quando o evento nao foi validado.

## Impacto

A integracao perde confiabilidade e a observabilidade do billing fica enganosa.

## Critérios de aceite

- [x] Falhas de validacao retornam status apropriado
- [x] O fluxo de webhook nao esconde eventos rejeitados
- [x] Os logs deixam claro o motivo da rejeicao
- [x] A resposta ao Stripe segue o contrato esperado

## Contexto

- `src/Triad.Io.Api/Services/StripeService.cs`
- `src/Triad.Io.Api/Controllers/BillingController.cs`

## Log de implementacao

Owner: backend-dev
Progress:
- `BillingController.Webhook()` retorna `StatusCode(result.StatusCode, ...)` quando `StripeService.HandleWebhookAsync` falha.
- Teste cobre assinatura ausente retornando 400: `BillingControllerTests.Webhook_ReturnsBadRequest_WhenStripeSignatureMissing`.

Next: manter teste e logs (sem voltar a responder 200 para rejeicoes).

## Revisao

