---
id: TASK-126
title: Refatorar nomenclatura tenant -> accountId (contratos, rotas e UI) com estrategia de compat/legacy
status: todo
agent: backend-dev
priority: high
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Reduzir ambiguidade no produto e no codigo ao padronizar onde `tenant` esta sendo usado como sinonimo de `AccountId`, alinhando contratos e rotas sem quebrar compatibilidade para clientes existentes.

## Criterios de aceite

- [ ] Catalogar pontos afetados (API routes, DTOs/contracts, claims JWT, UI strings) e classificar em: renomear, manter alias legacy, ou manter por semantica real de tenant
- [ ] Definir e documentar uma politica de compatibilidade (ex.: aceitar `TenantId` e `AccountId` por periodo, deprecacao planejada)
- [ ] Rotas `.../tenant/...` (ex.: admin) ganham alternativa `.../account/...` ou sao renomeadas com redirecionamento/alias controlado
- [ ] Contracts citados (ex.: LoginResponse/CompleteRegistrationResponse) passam a expor `AccountId` como campo primario, mantendo `TenantId` como legado quando necessario
- [ ] JwtTokenService para de introduzir `TenantId` como fonte de verdade; se mantido, fica explicitamente legacy e testado
- [ ] Textos e labels da UI substituem “tenant” quando o significado real for “conta” (account) e preservam “tenant” apenas quando for conceito de tenant de fato
- [ ] Atualizar documentacao interna relacionada e alinhar com `TASK-122`

## Contexto

- Backlog relacionado: `BUG-012-tenant-nomeado-como-accountid.md`, `BUG-013-runtime-tenants-path-inconsistente-prefix-vs-accountid.md`, `TASK-122-alinhar-documentacao-colecoes-e-termos-tenant.md`
- Evidencias (exemplos reportados): `src/Triad.Io.Web/Services/ApiGateway.cs` (rotas `/api/admin/tenant/*`), contracts com `TenantId`, `JwtTokenService` preenchendo `TenantId` como legacy, `ExportJobService` usando `tenant-export-*`, controllers/rotas `TenantAdminController`

