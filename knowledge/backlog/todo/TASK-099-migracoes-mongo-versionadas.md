---
id: TASK-099
title: Migracoes Mongo versionadas e explicitas
status: todo
agent: infra-dev
priority: medium
phase: 18
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Substituir mutacoes implicitas no startup por um fluxo de migracoes/versionamento mais claro e previsivel para o MongoDB.

## Critérios de aceite

- [ ] Existe um mecanismo explicito para aplicar migracoes de schema e dados
- [ ] Alteracoes de bootstrap nao ficam escondidas dentro do startup normal
- [ ] A execucao e idempotente e registrada em algum controle de versao
- [ ] O processo local continua simples de executar

## Contexto

- `src/Triad.Io.Api/Infrastructure/Mongo/MongoIndexInitializer.cs`
- `src/Triad.Io.Api/Infrastructure/Mongo/mongo-init.js`
- `src/Triad.Io.Api/Program.cs`

## Log de implementacao

- 2026-05-14: Criado fluxo explicito `MongoMigrationRunner` com migracoes versionadas registradas em `schema_migrations`.
- 2026-05-14: `MongoIndexInitializer` deixou de ser hosted service implicito e virou `MongoBootstrapper`, chamado por migracoes idempotentes.
- 2026-05-14: Adicionadas migracoes para indices atuais, limpeza MFA legada e seed base.

## Revisao

