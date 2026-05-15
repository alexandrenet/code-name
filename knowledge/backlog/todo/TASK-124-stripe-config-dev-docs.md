---
id: TASK-124
title: Stripe - documentar configuracao (secrets/price ids) e fluxo dev para validar checkout/portal
status: todo
agent: backend-dev
priority: high
phase: 19
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Fechar a lacuna de configuracao do Stripe para desenvolvimento/teste, garantindo que:
- Os `PriceIds` nao fiquem como vazio/placeholder sem explicacao
- O time saiba como configurar `SecretKey`, `WebhookSecret` e `PriceIds` por ambiente
- Exista um roteiro minimo para validar checkout/portal/webhook em dev

## Criterios de aceite

- [ ] `docs/setup.md` (ou doc equivalente) inclui variaveis necessarias para Stripe
- [ ] `appsettings.json` continua sem secrets reais, mas com chaves claras (`SET_IN_SECRET`) e instrucao de override via env
- [ ] Incluir exemplos de nomes de env vars (sem valores reais)
- [ ] Incluir passo a passo de validacao (ex.: Stripe CLI ou webhook test) sem vazar credenciais

## Contexto

- `src/Triad.Io.Api/appsettings.json` (Stripe)
- `src/Triad.Io.Api/Controllers/BillingController.cs`
- `src/Triad.Io.Api/Services/StripeService.cs`
- Backlog: `knowledge/backlog/active/TASK-108-billing-assinatura-estado-unico.md`, `knowledge/backlog/active/BUG-009-stripe-portal-e-customer-id.md`

## Log de implementacao


## Revisao

