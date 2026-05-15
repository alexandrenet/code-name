---
id: TASK-107
title: API publica com chaves de acesso
status: todo
agent: backend-dev
priority: medium
phase: 18
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Criar o gerenciamento de chaves de API para acesso publico a recursos do tenant, com autenticacao por key e escopo minimo.

## Critérios de aceite

- [ ] Tenant pode criar, listar, revogar e rotacionar chaves
- [ ] Middleware autentica requisicoes via API key
- [ ] Escopos ou permissoes por chave sao aplicados nas rotas publicas
- [ ] Auditoria registra criacao e revogacao das chaves
- [ ] A funcionalidade fica restrita aos planos previstos

## Contexto

- `knowledge/product/modules.md` - secao Integracoes e API Publica
- `knowledge/product/roadmap.md` - fase Enterprise
- `src/Triad.Io.Api/Program.cs`
- `src/Triad.Io.Api/Controllers/`

## Log de implementacao


## Revisao


