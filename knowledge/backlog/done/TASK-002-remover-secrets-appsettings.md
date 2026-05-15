---
id: TASK-002
title: Remover API keys hardcoded do appsettings.Development.json
status: done
agent: infra-dev
priority: high
created: 2026-05-12
updated: 2026-05-12
session: SESSION-2026-05-12-23-30
---

## Objetivo
As chaves de API do Gemini e OpenAI estão hardcoded no `src/Triad.Io.Api/appsettings.Development.json`, que é um arquivo versionado no repositório. Isso representa um vazamento de credenciais e viola a convenção de secrets do projeto.

## Critérios de aceite
- [x] `appsettings.Development.json` não contém nenhuma API key
- [x] As chaves permanecem configuradas via `dotnet user-secrets`
- [x] A senha SMTP também removida do arquivo versionado

## Contexto
Secrets devem estar apenas em `dotnet user-secrets` (local) ou variáveis de ambiente (produção).
Convenção documentada em `knowledge/conventions/backend.md`.

## Log de implementação
Removidas as chaves `AiProviders.Gemini.ApiKey`, `AiProviders.OpenAi.ApiKey` e `Smtp.Password` do `appsettings.Development.json`.
Substituídas por `SET_IN_SECRET` como placeholder indicativo.

## Revisão
APROVADO — sem impacto funcional, secrets já estavam em user-secrets.
