---
id: BUG-006
title: Endpoint OTLP da API nao aponta para Jaeger no compose
status: done
type: bug
agent: infra-dev
priority: medium
phase: 18
created: 2026-05-14
updated: 2026-05-14
related_task: TASK-078
---

## Problema

O compose sobe Jaeger, mas a API ainda usa `OpenTelemetry:Endpoint=http://localhost:4317` por padrao.
Dentro do container isso aponta para o proprio container da API, entao os traces nao chegam no Jaeger da rede.

## Impacto

A observabilidade local fica enganosa: o compose mostra Jaeger no ar, mas os traces nao sao coletados como esperado.

## Critérios de aceite

- [ ] A API exporta traces para o Jaeger do compose por padrao
- [ ] O endpoint OTLP usado no container e o endereco da rede Docker
- [ ] A configuracao local continua simples para execucao fora do compose
- [ ] A validacao local confirma que os traces sao enviados sem erro

## Contexto

- `docker-compose.yml`
- `src/Triad.Io.Api/appsettings.Development.json`
- `src/Triad.Io.Api/Program.cs`

## Log de implementacao


## Revisao


## Fechamento

Resolvido em 2026-05-14 com a API recebendo `OpenTelemetry__Endpoint=http://jaeger:4317` no compose.
Os envs efetivos do container confirmaram a mudanca e o readiness continuou respondendo `200`.
