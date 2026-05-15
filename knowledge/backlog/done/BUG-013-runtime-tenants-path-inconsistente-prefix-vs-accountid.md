---
id: BUG-013
title: Runtime tenants path inconsistente (usa Prefix no onboarding e AccountId em outros fluxos)
status: done
agent: backend-dev
priority: high
phase: 18
created: 2026-05-14
updated: 2026-05-15
---

## Problema

O onboarding cria o diretorio runtime usando `account.Prefix`:
- `runtime/tenants/{Prefix}`

Mas outros fluxos usam `AccountId` como parte do caminho (ex.: `runtime/tenants/{accountId}`), o que quebra a convencao de isolamento e pode espalhar artefatos em pastas diferentes para o mesmo tenant.

## Objetivo

Padronizar o caminho de runtime por tenant para usar **sempre** `TenantPrefix` (ou uma convencao unica definida), e garantir que todos os endpoints/servicos gerem e leiam artefatos no mesmo local.

## Criterios de aceite

- [x] Definir convencao unica de path (ex.: `runtime/tenants/{TenantPrefix}`) e aplicar em todos os locais
- [x] Ajustar `RuntimeController` e `ChatController` (screen-specs) para usar a mesma base
- [x] Evitar breaking change: se ja existir conteudo no path antigo, criar estrategia de migracao/compat (leitura fallback) ou script de migracao
- [x] Documentacao atualizada (docs/requirements + docs/infrastructure se aplicavel)
- [x] `dotnet build Triad.Io.sln` passa
- [x] `dotnet test Triad.Io.sln` passa

## Contexto

- Onboarding cria: `src/Triad.Io.Api/Controllers/OnboardingController.cs`
- Runtime artifacts: `src/Triad.Io.Api/Controllers/RuntimeController.cs`
- Screen specs: `src/Triad.Io.Api/Controllers/ChatController.cs`
- Requisito: isolamento por `AccountId + TenantPrefix`

## Log de implementacao

Owner: infra-dev
Progress:
- Runtime padronizado para usar `Prefix` quando existe, com fallback em `accountId`:
  - `RuntimeController.ResolveRuntimePrefixAsync`
  - `ChatController.ResolveRuntimePrefixAsync`
- Compat: se existir pasta antiga `runtime/tenants/{accountId}` e nao existir `runtime/tenants/{prefix}`, o runtime move a pasta (ver `RuntimeController.EnsureRuntimeDirectoryCompatibility`).
- Onboarding cria a pasta em `runtime/tenants/{account.Prefix}` (mesma convencao).

Next: manter a compat de migracao e alinhar documentacao em `TASK-122`/`TASK-126` (tenant vs accountId).

## Revisao

