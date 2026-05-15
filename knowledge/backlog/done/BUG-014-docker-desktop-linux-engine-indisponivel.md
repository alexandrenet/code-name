---
id: BUG-014
title: Docker compose falha por DockerDesktopLinuxEngine indisponivel (bloqueia smoke E2E)
status: done
type: bug
agent: infra-dev
priority: high
phase: 19
created: 2026-05-14
updated: 2026-05-15
---

## Problema

`docker compose up -d --build` falha antes de subir containers com:
- `open //./pipe/dockerDesktopLinuxEngine: The system cannot find the file specified`

`docker info` e `docker ps` falham com o mesmo erro, indicando que o daemon/engine (context desktop-linux) nao esta acessivel.

## Impacto

Bloqueia validacao smoke/E2E via Docker Compose (health, login, dashboard) mesmo quando build/test .NET passam.

## Criterios de aceite

- [x] Docker Desktop/engine acessivel (ex.: `docker info` e `docker ps` funcionam)
- [x] `docker compose up -d --build` sobe os servicos do repo com sucesso
- [x] Smoke minimo: `GET /health/ready` da API responde 200 via compose

## Repro

1) `docker info`
2) `docker ps`
3) `docker compose up -d --build`

## Log de implementacao

Owner: infra-dev
Progress:
- Confirmado que o erro acontece antes de qualquer build de container (falha no acesso ao daemon): `open //./pipe/dockerDesktopLinuxEngine`.
- Engine voltou a responder; `docker info` OK.
- `docker compose up -d --build` subiu os servicos com sucesso.
- Smoke via compose OK: `GET http://localhost:5100/health/ready` respondeu `200`.

Notes:
- Portas do compose: API `http://localhost:5100`, Web `http://localhost:5300`, Site `http://localhost:5200`.

## Revisao

