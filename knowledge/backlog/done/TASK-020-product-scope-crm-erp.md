---
id: TASK-020
title: Definição de escopo do produto — CRM + ERP modular com planos Basic/Pro/Enterprise
status: done
agent: pm
priority: high
created: 2026-05-13
updated: 2026-05-13
completed: 2026-05-13
---

## Contexto

O produto Triad.IO vai evoluir para uma plataforma integrada com CRM e ERP genéricos, modulares, prontos para atender qualquer tipo de negócio. O modelo de monetização é por assinatura, com 3 tiers:

- **Basic**: recursos mínimos para pequenas empresas (operação básica)
- **Pro**: módulos mais avançados e completos (crescimento)
- **Enterprise**: tudo do Pro + usuários ilimitados + módulo de IA (para criar recursos sob medida)

O módulo de IA (onde o usuário configura agentes e fluxos customizados) é exclusivo do Enterprise.

## Objetivo desta task

O PM deve produzir os seguintes documentos em `knowledge/`:

### 1. `knowledge/product/scope.md`
Visão geral do produto: o que é o Triad.IO, para quem é, proposta de valor, diferenciação de mercado.

### 2. `knowledge/product/modules.md`
Lista de todos os módulos planejados com descrição curta:

**CRM**
- Contatos e empresas
- Pipeline de vendas (kanban)
- Propostas e contratos
- Atividades e tarefas
- Relatórios e funil

**ERP**
- Financeiro (contas a pagar/receber, fluxo de caixa)
- Faturamento e NF-e (integração futura)
- Estoque e produtos
- Compras e fornecedores
- Relatórios financeiros

**Plataforma**
- Multi-tenant com isolamento por empresa
- Gestão de usuários e perfis de acesso
- Notificações e alertas
- Integrações (webhooks, API pública)
- IA: criação de agentes, fluxos e relatórios personalizados (Enterprise)

### 3. `knowledge/product/subscription-matrix.md`
Tabela detalhada com cada feature/módulo e qual tier(s) tem acesso.

### 4. `knowledge/product/roadmap.md`
Roadmap em fases:
- **Fase 1 — Fundação** (atual): auth, chat IA, shell da aplicação
- **Fase 2 — CRM Basic**: contatos, tarefas, pipeline simplificado
- **Fase 3 — ERP Basic**: financeiro simples, fluxo de caixa
- **Fase 4 — Pro**: módulos avançados de CRM e ERP
- **Fase 5 — Enterprise**: IA customizável, API pública, usuários ilimitados

### 5. Backlog de tasks técnicas

Após os documentos, criar ao menos 5 tasks em `knowledge/backlog/todo/` para as primeiras funcionalidades da Fase 2 (CRM Basic).

## Restrições do PM

- Ser genérico: o produto deve funcionar para qualquer tipo de negócio (serviços, varejo, indústria)
- Ser pragmático: não planejar features que não conseguimos construir com .NET 10 + MongoDB
- API pública e NF-e são integrações futuras — documentar mas não bloquear o roadmap nelas
- O módulo de IA já existe (chat com Gemini) — o Enterprise expande isso com configuração pelo usuário

## Definition of Done
- [x] `knowledge/product/scope.md` criado
- [x] `knowledge/product/modules.md` criado
- [x] `knowledge/product/subscription-matrix.md` criado
- [x] `knowledge/product/roadmap.md` criado
- [x] Ao menos 5 tasks de Fase 2 criadas em `backlog/todo/` (TASK-021 a TASK-026)
- [x] Task movida para `done/`
