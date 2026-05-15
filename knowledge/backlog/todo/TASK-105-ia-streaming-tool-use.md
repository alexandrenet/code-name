---
id: TASK-105
title: IA com streaming e tool use
status: todo
agent: ai-engineer
priority: high
phase: 18
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Evoluir o chat de IA para respostas em streaming e uso de ferramentas, deixando de depender apenas do roteamento por string e aproximando o fluxo de uma IA operacional de verdade.

## Critérios de aceite

- [ ] Respostas podem ser transmitidas em streaming para a UI
- [ ] O motor de IA consegue acionar ferramentas ou funcoes do dominio
- [ ] O fluxo atual de confirmacao e aprovacao continua funcionando
- [ ] Falhas de provider nao derrubam a conversa inteira
- [ ] A implementacao respeita os limites dos modelos e providers configurados

## Contexto

- `knowledge/architecture/overview.md` - secao Chat / IA
- `src/Triad.Io.Api/AI/AiChatClient.cs`
- `src/Triad.Io.Api/Controllers/ChatController.cs`
- `src/Triad.Io.Domain/Chat/`

## Log de implementacao


## Revisao


