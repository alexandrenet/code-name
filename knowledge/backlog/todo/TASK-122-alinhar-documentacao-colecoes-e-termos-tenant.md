---
id: TASK-122
title: Alinhar documentacao (requisitos/modelo Mongo) com colecoes reais e nomenclatura (AccountId/TenantPrefix)
status: todo
agent: backend-dev
priority: high
phase: 19
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Corrigir divergencias entre documentacao e implementacao, especialmente:
- Requisitos e modelo Mongo citam colecoes/nomenclaturas que nao batem com o codigo atual (ex.: `onboarding_agreements` vs `term_agreements`, `tenant_subscriptions` vs `account_plan_subscriptions`).
- Uso ambiguo de "tenant" como se fosse `AccountId`.

## Criterios de aceite

- [ ] Atualizar `docs/mongodb-model.md` para refletir as colecoes reais e convencoes atuais
- [ ] Atualizar `docs/requirements/triad_io_requisitos.md` onde houver mismatch (mantendo historico/observacao se necessario)
- [ ] Padronizar termos no codigo: `accountId` para identificador da conta e `tenantPrefix` para prefixo
- [ ] Onde fizer sentido, incluir claim/campo explicito para `tenantPrefix` (sem substituir `accountId`)
- [ ] Garantir que o fluxo de onboarding e runtime seguem a mesma convencao

## Referencias

- `docs/mongodb-model.md`
- `docs/requirements/triad_io_requisitos.md`
- `knowledge/product/modules.md`
- BUG relacionado: `knowledge/backlog/active/BUG-012-tenant-nomeado-como-accountid.md`
- BUG relacionado: `knowledge/backlog/active/BUG-013-runtime-tenants-path-inconsistente-prefix-vs-accountid.md`

## Log de implementacao


## Revisao

