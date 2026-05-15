---
id: TASK-121
title: Auditoria de paridade (Roadmap x Requisitos x Entregue) e criacao de tasks faltantes
status: todo
agent: pm
priority: high
phase: 19
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Fazer um doublecheck completo para garantir que:
- Tudo que esta documentado como entregue em fases passadas (especialmente Fase 1) esta realmente implementado e valido.
- Tudo que esta no arquivo de requisitos do Triad.IO esta mapeado no backlog (done/active/todo) ou explicitamente marcado como futuro.
- Qualquer gap vire task/bug com prioridade apropriada (alta quando bloquear ou contrariar o requisito).

## Escopo

- Validar Fase 1 (Fundacao) do `knowledge/product/roadmap.md` item a item:
  - Auth multi-step (registro, verificacao email, senha, termos)
  - JWT Bearer + sessao Web
  - Chat IA (Gemini + OpenAI fallback)
  - Historico no MongoDB
  - Multi-tenant (AccountId + TenantPrefix)
  - Seed planos Basic/Pro/Enterprise
  - Shell base (sidebar + navegacao)
  - Landing responsiva
  - Docker Compose dev local
- Mapear requisitos do `docs/requirements/triad_io_requisitos.md` para:
  - backlog `done` (entregue)
  - backlog `active` (em andamento)
  - backlog `todo` (planejado)
  - `Nao Contemplado` (futuro)
- Identificar divergencias de documentacao (modelo Mongo vs colecoes reais vs requisitos).

## Criterios de aceite

- [ ] Gerar uma matriz (tabela) com colunas: `Requisito/Entregavel`, `Fonte`, `Status (done/active/todo/futuro)`, `Evidencia (arquivo/task)`, `Gap/acao`
- [ ] Para cada gap, criar uma task/bug no backlog com criterio de aceite claro
- [ ] Marcar gaps criticos como prioridade high

## Referencias

- `knowledge/product/roadmap.md`
- `docs/requirements/triad_io_requisitos.md`
- `knowledge/backlog/README.md`
- `docs/mongodb-model.md`

## Log de implementacao


## Revisao

