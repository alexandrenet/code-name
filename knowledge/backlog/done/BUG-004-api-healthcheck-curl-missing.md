---
id: BUG-004
title: Healthcheck do API depende de curl inexistente na imagem
status: done
type: bug
agent: infra-dev
priority: medium
phase: 17
created: 2026-05-14
updated: 2026-05-14
related_task: TASK-056
---

## Problema

Ao reconstruir a API para validar a integracao Google Calendar da TASK-056, o container ficou preso em `health: starting`.
O healthcheck configurado no Dockerfile chama `curl`, mas a imagem base da API nao contem esse binario.

## Impacto

A API nunca alcanca estado saudavel no Docker, o que atrapalha a validacao operacional e pode mascarar problemas reais de inicializacao.

## Critérios de aceite

- [ ] O healthcheck da API nao depende de ferramentas ausentes na imagem.
- [ ] `docker compose ps` mostra a API como `healthy` apos a inicializacao normal.
- [ ] A mudanca nao quebra o build/publish da API.
- [ ] Validacao local confirma que a API continua respondendo em `/health/ready`.

## Delegação

Bug reportado pelo @pm durante a validacao da TASK-056 e delegado para @infra-dev em 2026-05-14. Execucao autonoma conforme knowledge/conventions/agents.md.

## Fechamento

Resolvido em 2026-05-14 com a instalacao de `curl` na imagem final da API antes do `HEALTHCHECK`.
O container voltou a ficar `healthy` no Docker e `/health/ready` respondeu com `200`.
