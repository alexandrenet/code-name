---
id: TASK-110
title: Cobertura de testes criticos expandida
status: active
agent: backend-dev
priority: medium
phase: 18
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Ampliar a cobertura automatizada para os fluxos que ainda estao sem teste e concentram risco real de regressao.

## Critérios de aceite

- [ ] Existe cobertura para billing e Stripe
- [ ] Existem testes para exportacao, permissao e onboarding
- [ ] Os novos testes validam os caminhos principais e os erros relevantes
- [ ] O conjunto continua rapido e sem banco real quando possivel

## Contexto

- `src/Triad.Io.Api.Tests/`
- `src/Triad.Io.Api/Controllers/BillingController.cs`
- `src/Triad.Io.Api/Controllers/OnboardingController.cs`
- `src/Triad.Io.Api/Services/ExportJobService.cs`

## Log de implementacao

Owner: backend-dev
Next: (P9) Apos P0-P6 estabilizar, adicionar testes para billing/webhook/export/auth/onboarding cobrindo sucesso+erros mais provaveis.


## Revisao

