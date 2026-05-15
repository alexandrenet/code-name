---
id: TASK-009
title: Validar visibilidade do agente no endpoint GET /api/chat/history/{agentId}
status: done
agent: backend-dev
priority: low
created: 2026-05-12
updated: 2026-05-12
session: SESSION-2026-05-12-23-30
---

## Objetivo
O endpoint `GET /api/chat/history/{agentId}` retorna histórico sem verificar se o agente pertence ao plano do tenant. Um usuário poderia consultar histórico de agentes que não tem acesso, mesmo que o histórico só exista se ele já tiver interagido.

## Critérios de aceite
- [x] Antes de retornar o histórico, verificar se o agente é visível para o tenant (mesma lógica do `GET /api/chat/agents`)
- [x] Retornar `404` se o agente não existir ou `403` se não pertencer ao plano do tenant
- [x] Build: 0 erros, 0 warnings

## Contexto
- `src/Triad.Io.Api/Controllers/ChatController.cs` — endpoint `GET /api/chat/history/{agentId}`
- Lógica de visibilidade já existe em `GET /api/chat/agents` — reutilizar
- Ressalva identificada pelo @reviewer na revisão da TASK-006
- Convenções: `knowledge/conventions/backend.md`

## Log de execução

**Data:** 2026-05-12

**O que foi feito:**
Adicionada verificação de visibilidade do agente no método `GetHistory` em `ChatController.cs`, antes de buscar o histórico no MongoDB.

**Lógica implementada:**
1. Busca o agente por `agentId` — retorna `404` se não encontrado.
2. Se `tenantId != "platform"`: carrega a subscription ativa do tenant e verifica `agent.IsGeneric || agent.VisiblePlanIds.Contains(planId)`. Retorna `403` se não visível.
3. Se `tenantId == "platform"`: acesso total (sem verificação de plano).
4. Somente após a verificação busca o histórico no MongoDB.

**Arquivo alterado:**
- `src/Triad.Io.Api/Controllers/ChatController.cs` — método `GetHistory(string agentId, CancellationToken cancellationToken)`
