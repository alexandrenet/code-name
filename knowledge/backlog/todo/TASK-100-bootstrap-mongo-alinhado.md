---
id: TASK-100
title: Bootstrap do Mongo alinhado ao runtime
status: todo
agent: infra-dev
priority: low
phase: 18
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Revisar o `mongo-init.js` para evitar divergencia entre bootstrap manual e o comportamento real do runtime da aplicacao.

## Critérios de aceite

- [ ] O bootstrap nao diverge das colecoes e indices reais
- [ ] O script manual nao cria falsa sensacao de ambiente pronto
- [ ] O setup de banco vazio fica documentado de forma clara
- [ ] A manutencao futura fica centralizada em uma unica fonte de verdade

## Contexto

- `src/Triad.Io.Api/Infrastructure/Mongo/mongo-init.js`
- `src/Triad.Io.Api/Infrastructure/Mongo/MongoIndexInitializer.cs`
- `docker-compose.yml`

## Log de implementacao

- 2026-05-14: `mongo-init.js` reduzido a smoke check da colecao `schema_migrations`, evitando duplicar indices/collections/seeds fora do runtime.
- 2026-05-14: Documentacao atualizada para apontar `MongoMigrationRunner` como fonte de verdade de bootstrap.
- 2026-05-14: `docker-compose.yml` ganhou healthcheck de Mongo e a API passa a aguardar Mongo saudavel.

## Revisao

