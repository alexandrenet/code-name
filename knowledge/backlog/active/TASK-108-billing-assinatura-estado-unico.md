---
id: TASK-108
title: Billing e assinatura com estado unico
status: active
agent: backend-dev
priority: high
phase: 18
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Unificar a verdade de assinatura e billing para que checkout, webhook, limites e UI leiam e escrevam o mesmo modelo.

## Critérios de aceite

- [ ] O fluxo de billing atualiza a mesma fonte de assinatura usada pelos limites
- [ ] Stripe checkout e portal conseguem concluir sem campos placeholder
- [ ] O status exibido no dashboard bate com o status usado pelo enforcement
- [ ] O webhook de pagamento faz a transicao esperada de plano

## Contexto

- `src/Triad.Io.Api/Controllers/BillingController.cs`
- `src/Triad.Io.Api/Services/StripeService.cs`
- `src/Triad.Io.Api/Services/PlanLimitService.cs`
- `src/Triad.Io.Domain/Accounts/Account.cs`

## Log de implementacao

Owner: backend-dev
Next: (P3) Definir modelo unico de assinatura (Account.Subscription como source of truth) e alinhar checkout/webhook/PlanLimitService/dashboard ao mesmo estado.


## Revisao

