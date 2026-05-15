---
id: TASK-114
title: Financeiro - importacao OFX/CNAB e conciliacao bancaria
status: todo
agent: backend-dev
priority: medium
phase: 19
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Expandir o modulo financeiro para suportar importacao de extratos (OFX e/ou CNAB) e reconciliacao/consolidacao com lancamentos do ERP.

## Criterios de aceite

- [ ] Endpoint para upload/importacao de arquivo OFX (minimo) e parsing robusto
- [ ] (Opcional) Suporte CNAB se documentado/necessario no produto alvo
- [ ] Persistir extrato importado e itens normalizados para reconciliacao
- [ ] Tela/endpoint de conciliacao: sugerir matchs por valor/data/descricao e permitir ajuste manual
- [ ] Regras de acesso por plano/permissao respeitadas (Pro+)
- [ ] Logs/auditoria de importacao e conciliacao

## Contexto

- Benchmark: `docs/requirements/marketup_erp_requisitos.md` (Financeiro: OFX/CNAB, conciliacao)
- Triad.IO: `docs/requirements/triad_io_requisitos.md` (Paridade Desejavel)
- `knowledge/product/roadmap.md` (ERP Basic / Pro Completo)

## Log de implementacao


## Revisao

