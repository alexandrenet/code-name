---
id: BUG-007
title: Limite de contatos nao e aplicado de forma centralizada
status: done
type: bug
agent: backend-dev
priority: high
phase: 18
created: 2026-05-14
updated: 2026-05-15
related_task: TASK-025
---

## Problema

Ha um TODO explicito para injetar `IPlanLimitService` no `CrmContactService`, mas o limite de contatos ainda nao e checado de forma centralizada.
Hoje o create HTTP bloqueia uma parte do fluxo, enquanto importacao e inbound webhook conseguem inserir direto no Mongo.

## Impacto

O plano Basic pode ultrapassar o teto de contatos por caminhos alternativos, quebrando o enforcement de negocio.

## Critérios de aceite

- [x] O limite de contatos e validado dentro do servico central
- [x] Criacao, importacao e webhook respeitam a mesma regra
- [x] Basic nao consegue ultrapassar o teto por caminho alternativo
- [x] O comportamento e coberto por testes

## Contexto

- `src/Triad.Io.Api/Services/CrmContactService.cs`
- `src/Triad.Io.Api/Controllers/CrmController.cs`
- `src/Triad.Io.Api/Services/InboundWebhookProcessor.cs`

## Log de implementacao

Owner: backend-dev
Progress:
- `CrmContactService` valida limite via `IPlanLimitService` em `EnsureCanAddContactsAsync` (CreateContactAsync/CreateManyAsync).
- `InboundWebhookProcessor` usa `CrmContactService.CreateContactAsync` (webhook respeita limite).
- `CsvImportService` agora usa `CrmContactService.CreateManyAsync` (import respeita limite).
- Teste cobre import excedendo limite:
  - `CsvImportServiceTests.ImportContactsAsync_EnforcesPlanLimit_ViaCrmContactService`

Next: manter teste evitando regressao e alinhar resposta de erro no endpoint de import (quando estourar limite).

## Revisao

