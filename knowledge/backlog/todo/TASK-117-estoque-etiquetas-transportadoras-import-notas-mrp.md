---
id: TASK-117
title: Estoque (Pro+) - etiquetas, transportadoras, importacao de notas e MRP
status: todo
agent: backend-dev
priority: low
phase: 19
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Expandir o modulo de estoque para atender operacao mais completa: etiquetas, transportadoras, importacao de notas de compra e suporte a producao/MRP (quando aplicavel).

## Criterios de aceite

- [ ] Etiquetas: endpoint/modelo para gerar etiquetas de produtos (formato minimo e templates)
- [ ] Transportadoras: cadastro e vinculacao a pedidos/entregas (quando existir fluxo)
- [ ] Importacao de notas de compra: ingestao de documento (ex.: XML/PDF) e geracao de entrada/movimentacao
- [ ] Producao (MRP): pelo menos modelagem inicial (listas de materiais/ordens) e backlog de iteracao
- [ ] Permissoes por modulo e auditoria (Pro+)

## Contexto

- Benchmark: `docs/requirements/marketup_erp_requisitos.md` (Estoque: etiquetas, importacao de notas, MRP, transportadoras)
- Triad.IO: `knowledge/product/modules.md` (Estoque e produtos) e `docs/requirements/triad_io_requisitos.md`

## Log de implementacao


## Revisao

