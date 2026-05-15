---
id: BUG-008
title: Claims de role e autorizacao estao incoerentes
status: active
type: bug
agent: backend-dev
priority: high
phase: 18
created: 2026-05-14
updated: 2026-05-14
related_task: TASK-058
---

## Problema

Os JWTs carregam `ClaimTypes.Role`, mas partes do backend leem o claim literal `role` e outras esperam valores como `Admin,Owner`.
Isso pode bloquear fluxos legitimos de admin e causar autorizacao inconsistente entre controllers.

## Impacto

Usuario valido pode perder acesso a telas ou endpoints que deveria enxergar.
O comportamento varia entre rotas e fica dificil de diagnosticar.

## Critérios de aceite

- [ ] O uso de claims de role fica padronizado
- [ ] Controllers e policies leem a mesma fonte de verdade
- [ ] Acesso de admin/owner nao quebra por incompatibilidade de claim
- [ ] Ha cobertura de teste para o contrato de autorizacao

## Contexto

- `src/Triad.Io.Api/Security/JwtTokenService.cs`
- `src/Triad.Io.Api/Controllers/AccountController.cs`
- `src/Triad.Io.Api/Controllers/TenantAdminController.cs`

## Log de implementacao

Owner: backend-dev
Next: (P4) Padronizar claim de role (ClaimTypes.Role vs "role") e normalizar valores; adicionar testes de autorizacao para Admin/Owner.


## Revisao

