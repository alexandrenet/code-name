---
id: TASK-101
title: Health signal da API mais representativo
status: todo
agent: infra-dev
priority: medium
phase: 18
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Revisar o sinal de health da API para refletir melhor a saude real do ambiente local, incluindo o que importa para operacao e validacao.

## Critérios de aceite

- [ ] O sinal de health deixa claro o que e readiness e o que e degradacao
- [ ] As checagens relevantes ficam visiveis no resultado do endpoint
- [ ] O comportamento no Docker continua util para diagnostico rapido
- [ ] A documentacao explica o que o health realmente cobre

## Contexto

- `src/Triad.Io.Api/Dockerfile`
- `src/Triad.Io.Api/Program.cs`
- `src/Triad.Io.Api/Infrastructure/HealthChecks/`

## Log de implementacao

- 2026-05-14: Adicionado `/health/live` para liveness HTTP simples.
- 2026-05-14: `/health/ready` agora considera configuracao obrigatoria, MongoDB e migracoes aplicadas.
- 2026-05-14: `/health` retorna JSON detalhado com status, duracao, tags e dados de todos os checks, permitindo degradacao de SMTP/memoria sem quebrar readiness.

## Revisao

