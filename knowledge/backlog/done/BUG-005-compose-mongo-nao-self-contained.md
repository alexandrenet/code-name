---
id: BUG-005
title: Compose da API aponta Mongo fora da rede do Docker
status: done
type: bug
agent: infra-dev
priority: high
phase: 18
created: 2026-05-14
updated: 2026-05-14
related_task: TASK-056
---

## Problema

O `docker-compose.yml` sobe um container `mongo`, mas o serviço `api` continua usando `mongodb://host.docker.internal:27017`.
Isso torna o setup local menos portavel e o banco do compose deixa de ser a fonte real usada pela API.

## Impacto

O ambiente local pode funcionar de forma diferente dependendo da maquina e do Docker Desktop.
O container de Mongo existente no compose fica subutilizado e a reproducao do ambiente perde confiabilidade.

## Critérios de aceite

- [ ] A API usa o Mongo do proprio compose por padrao
- [ ] O ambiente continua funcionando em Docker Desktop e em outras instalacoes Docker
- [ ] A documentacao local fica alinhada ao fluxo real do compose
- [ ] `docker compose up` sobe a stack sem depender do host local para o banco

## Contexto

- `docker-compose.yml`
- `docs/setup.md`
- `README.md`

## Log de implementacao


## Revisao


## Fechamento

Resolvido em 2026-05-14 com a API passando a usar o Mongo do proprio compose (`mongodb://mongo:27017`).
O container `triad-io-api` voltou a ficar `healthy` no Docker.
