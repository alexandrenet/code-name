---
id: TASK-112
title: Onboarding e settings com persistencia real
status: active
agent: fullstack
priority: medium
phase: 18
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Eliminar os trechos que ainda parecem concluidos na UI, mas nao persistem estado real ou nao tratam falhas corretamente.

## Critérios de aceite

- [ ] Settings salva display name e pedido de reset de forma real
- [ ] Onboarding trata falhas de criacao de contato e convite antes de concluir
- [ ] O fluxo informa erros ao usuario com clareza
- [ ] O estado persistido nao fica apenas visual

## Contexto

- `src/Triad.Io.Web/Components/Pages/SettingsPage.razor`
- `src/Triad.Io.Web/Components/Shared/OnboardingWizard.razor`
- `src/Triad.Io.Api/Controllers/AccountController.cs`
- `src/Triad.Io.Api/Controllers/OnboardingController.cs`

## Log de implementacao

Owner: backend-dev
Next: (P10) Garantir persistencia real via AccountController/OnboardingController e contratos de erro claros; acoplar ajustes de UI em follow-up se preciso.


## Revisao

