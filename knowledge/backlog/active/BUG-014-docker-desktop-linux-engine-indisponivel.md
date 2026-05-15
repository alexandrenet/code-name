---
id: BUG-014
title: Docker compose falha por DockerDesktopLinuxEngine indisponivel (bloqueia smoke E2E)
status: active
type: bug
agent: infra-dev
priority: high
phase: 19
created: 2026-05-14
updated: 2026-05-14
---

## Problema

`docker compose up -d --build` falha antes de subir containers com:
- `open //./pipe/dockerDesktopLinuxEngine: The system cannot find the file specified`

`docker info` e `docker ps` falham com o mesmo erro, indicando que o daemon/engine (context desktop-linux) nao esta acessivel.

## Impacto

Bloqueia validacao smoke/E2E via Docker Compose (health, login, dashboard) mesmo quando build/test .NET passam.

## Criterios de aceite

- [ ] Docker Desktop/engine acessivel (ex.: `docker info` e `docker ps` funcionam)
- [ ] `docker compose up -d --build` sobe os servicos do repo com sucesso
- [ ] Smoke minimo: `GET /health/ready` da API responde 200 via compose

## Repro

1) `docker info`
2) `docker ps`
3) `docker compose up -d --build`

## Log de implementacao


## Revisao

