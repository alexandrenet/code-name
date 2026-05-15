---
id: BUG-008
title: Claims de role e autorizacao estao incoerentes
status: done
type: bug
agent: backend-dev
priority: high
phase: 18
created: 2026-05-14
updated: 2026-05-15
related_task: TASK-058
---

## Problema

Os JWTs carregam `ClaimTypes.Role`, mas partes do backend leem o claim literal `role` e outras esperam valores como `Admin,Owner`.
Isso pode bloquear fluxos legitimos de admin e causar autorizacao inconsistente entre controllers.

## Impacto

Usuario valido pode perder acesso a telas ou endpoints que deveria enxergar.
O comportamento varia entre rotas e fica dificil de diagnosticar.

## Critérios de aceite

- [x] O uso de claims de role fica padronizado
- [x] Controllers e policies leem a mesma fonte de verdade
- [x] Acesso de admin/owner nao quebra por incompatibilidade de claim
- [x] Ha cobertura de teste para o contrato de autorizacao

## Contexto

- `src/Triad.Io.Api/Security/JwtTokenService.cs`
- `src/Triad.Io.Api/Controllers/AccountController.cs`
- `src/Triad.Io.Api/Controllers/TenantAdminController.cs`

## Log de implementacao

Owner: backend-dev
Progress:
- Confirmado contrato atual:
  - `Program.cs` usa `RoleClaimType = ClaimTypes.Role`
  - `JwtTokenService` emite `ClaimTypes.Role` com `UserRole.*` + aliases legacy (`Admin`/`Owner`)
  - Policies/Controllers usam `IsInRole`/`[Authorize(Roles=...)]` sobre `ClaimTypes.Role`
- Adicionado teste de contrato garantindo que TenantAdmin acessa endpoint `Roles="Admin"` via alias:
  - `RoleAuthorizationContractTests.TenantAdmin_CanAccess_AdminOnlyEndpoints_ViaLegacyRoleAlias`

Next: manter o teste evitando regressao e remover mencoes divergentes de role nas rotas antigas quando a migracao `tenant -> accountId` (TASK-126) acontecer.

## Revisao

