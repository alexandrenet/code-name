---
id: BUG-009
title: Portal Stripe depende de customer id nao persistido
status: active
type: bug
agent: backend-dev
priority: medium
phase: 18
created: 2026-05-14
updated: 2026-05-15
related_task: TASK-075
---

## Problema

O portal Stripe existe, mas o fluxo ainda admite que o `CustomerId` nao esta armazenado.
Os `price_*` em appsettings continuam como placeholder, entao o fluxo de assinatura nao fecha de ponta a ponta.

## Impacto

O usuario nao consegue finalizar ou gerenciar assinatura de forma confiavel.
O billing fica preso em um meio termo entre mock e producao.

## Critérios de aceite

- [x] O tenant guarda o customer id da assinatura
- [ ] Os price ids deixam de ser placeholders
- [x] O portal abre com o customer correto
- [ ] O fluxo nao retorna erro de "missing customer id" em uso normal

## Contexto

- `src/Triad.Io.Api/Controllers/BillingController.cs`
- `src/Triad.Io.Api/appsettings.json`
- `src/Triad.Io.Domain/Accounts/Account.cs`

## Log de implementacao

Owner: backend-dev
Progress:
- Persistencia existe em `Account.Subscription`:
  - `SubscriptionInfo.StripeCustomerId` / `StripeSubscriptionId` em `Triad.Io.Domain/Accounts/Account.cs`
  - `StripeService` atualiza `Account.Subscription.*` durante webhook (ver `StripeService.cs`).
- Portal ja usa `Account.Subscription.StripeCustomerId` (ou subscription mais recente) para abrir sessao.

Next: (P2) Remover placeholders dos `PriceIds` com configuracao por ambiente e documentar fluxo dev (TASK-124), para que o checkout/webhook/portal fechem ponta a ponta.


## Revisao
