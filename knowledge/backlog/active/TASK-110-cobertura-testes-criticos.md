---
id: TASK-110
title: Cobertura de testes criticos expandida
status: active
agent: backend-dev
priority: medium
phase: 18
created: 2026-05-14
updated: 2026-05-15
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
Progress:
- Adicionado testes basicos para BillingController (validacoes e propagacao de erro do StripeService)
- Adicionado teste de onboarding para conflito quando e-mail ja esta em uso

Next: (P9) Completar cobertura para exportacao/permissoes e cenarios de billing/Stripe (incluindo success paths com mocks) sem depender de banco real quando possivel.


## Revisao
