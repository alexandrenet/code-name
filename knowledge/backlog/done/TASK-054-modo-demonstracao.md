---
id: TASK-054
title: Modo de demonstração com dados fictícios
status: done
agent: backend-dev
priority: low
phase: 8
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Criar um tenant de demonstração com dados fictícios pré-populados (10 contatos, 3 empresas,
5 deals, 10 produtos ERP, 5 pedidos). Um endpoint público retorna credenciais temporárias
de readonly access para este tenant.

## Backend

### Endpoint público `POST /api/auth/demo`
Sem auth. Cria (ou recupera) uma sessão de demo com TTL de 2 horas:
- Cria token JWT com role `demo_readonly` e tenant_id `DEMO`
- Retorna `{ accessToken, expiresAt, note: "Sessão de demonstração — dados fictícios" }`

### Seed de dados demo

Script de seed `src/Triad.Io.Api/Infrastructure/DemoDataSeeder.cs`:
- Executado como `IHostedService` somente se `appsettings.json` tem `"Demo:Enabled": true`
- Verifica se tenant DEMO já tem dados — se sim, pula
- Insere dados fictícios: 10 contatos (nomes brasileiros), 3 empresas, 5 deals em estágios variados, 10 produtos ERP com estoque, 5 pedidos (Draft a Delivered)

### Proteção readonly

Middleware `DemoReadOnlyMiddleware`:
- Intercepta requisições com role `demo_readonly`
- Bloqueia métodos POST/PUT/DELETE retornando 403 `{ "error": "demo_readonly" }`
- Permite apenas GET

## Critérios de aceite
- [ ] `POST /api/auth/demo` retorna token JWT com TTL de 2 horas
- [ ] Token tem role `demo_readonly` e tenant `DEMO`
- [ ] DemoDataSeeder popula dados na inicialização se `Demo:Enabled: true`
- [ ] DemoReadOnlyMiddleware bloqueia mutações com 403
- [ ] Dados fictícios coerentes (nomes, SKUs, valores realistas)

## Dependências
- Todas as entidades de domínio devem existir
