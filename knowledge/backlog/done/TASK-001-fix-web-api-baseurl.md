---
id: TASK-001
title: Corrigir BaseUrl da API no appsettings.Development.json do Web
status: done
agent: infra-dev
priority: high
created: 2026-05-12
updated: 2026-05-12
session: SESSION-2026-05-12-23-30
---

## Objetivo
O arquivo `src/Triad.Io.Web/appsettings.Development.json` aponta `Api.BaseUrl` para `http://localhost:5282/`, mas a API roda na porta `5100`. Isso causa falha em todas as chamadas do Web para a API em ambiente de desenvolvimento, resultando em "Internal server error" no chat e demais funcionalidades.

## Critérios de aceite
- [x] `appsettings.Development.json` do Web aponta para `http://localhost:5100/`
- [x] Chat responde corretamente em desenvolvimento local

## Contexto
Descoberto durante validação inicial da aplicação em 2026-05-12.
Bug introduzido no commit da estrutura inicial — porta incorreta configurada manualmente.

## Log de implementação
Corrigido `Api.BaseUrl` de `http://localhost:5282/` para `http://localhost:5100/` em `src/Triad.Io.Web/appsettings.Development.json`.

## Revisão
APROVADO — correção trivial, sem impacto colateral.
