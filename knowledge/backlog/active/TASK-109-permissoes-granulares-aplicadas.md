---
id: TASK-109
title: Permissoes granulares aplicadas nas rotas
status: active
agent: backend-dev
priority: high
phase: 18
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Aplicar de verdade as permissoes granulares que ja existem no dominio e no handler de autorizacao.

## Critérios de aceite

- [ ] Policies de permissao sao registradas e usadas nas rotas
- [ ] Modulos como export, import, deals e orders deixam de depender so de role/plano
- [ ] Admin e Owner recebem acesso previsivel e consistente
- [ ] Ha cobertura de teste para os caminhos de autorizacao

## Contexto

- `src/Triad.Io.Api/Authorization/PermissionAuthorizationHandler.cs`
- `src/Triad.Io.Domain/Security/UserPermissions.cs`
- `src/Triad.Io.Api/Program.cs`
- `src/Triad.Io.Api/Controllers/`

## Log de implementacao

Owner: backend-dev
Next: (P5) Mapear rotas criticas e aplicar policies de permissao; alinhar com BUG-008 antes para evitar contrato de auth instavel.


## Revisao

