---
id: BUG-012
title: Uso incorreto de tenant como AccountId (renomear para accountId)
status: active
agent: backend-dev
priority: high
phase: 18
created: 2026-05-14
updated: 2026-05-15
---

## Problema

Foram identificados pontos no codigo onde o termo `tenant` esta sendo usado para representar apenas `AccountId`.

O produto utiliza multi-tenant com isolamento por `AccountId` + `TenantPrefix`. O `tenant` nao deve ser representado apenas por `AccountId`.

## Objetivo

Refatorar onde o codigo usa `tenant` como `AccountId`, renomeando para `accountId` e ajustando contratos/claims/chaves internas para evitar ambiguidade.

## Criterios de aceite

- [ ] Onde for apenas `AccountId`, usar nome `accountId` (variaveis, parametros, metodos, DTOs quando aplicavel)
- [ ] Evitar quebra de compatibilidade externa: manter aliases/compat se necessario em endpoints/claims
- [ ] Atualizar testes e documentacao interna relacionada
- [ ] `dotnet build Triad.Io.sln` passa
- [ ] `dotnet test Triad.Io.sln` passa

## Contexto

- `knowledge/product/modules.md` (multi-tenant: AccountId + TenantPrefix)
- `docs/mongodb-model.md` (tenants, prefix)

## Log de implementacao

Owner: backend-dev
Progress:
- Identificado que os usos restantes de `tenant` estao majoritariamente em rotas/conceito (ex.: `api/admin/tenant/*`) e comentarios.
- Os pontos onde `tenant` aparece como identificador (accountId) serao tratados de forma incremental na `TASK-126` (contratos, rotas e UI com estrategia de compat/legacy).

Next: executar `TASK-126` para refatorar nomenclatura tenant -> accountId (contratos/rotas/UI) sem breaking change.


## Revisao
