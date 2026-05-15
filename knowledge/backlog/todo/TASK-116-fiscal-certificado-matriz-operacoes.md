---
id: TASK-116
title: Fiscal (Fase 5+) - certificado A1/A3, matriz fiscal e operacoes
status: todo
agent: backend-dev
priority: low
phase: 19
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Detalhar e iniciar a base do modulo fiscal (Enterprise/Fase 5+), cobrindo suporte a certificado digital e parametrizacao fiscal (matriz fiscal), alem de eventos operacionais (ex.: inutilizacao, carta de correcao).

## Criterios de aceite

- [ ] Definir entidade/configuracao fiscal do tenant (CRT, regras base, matriz fiscal)
- [ ] Suporte a certificado A1 (upload seguro, criptografia em repouso, expiracao/renovacao)
- [ ] (Opcional) Estrutura para A3 via componente local/desktop (documentacao e hooks)
- [ ] Registrar eventos fiscais (ex.: inutilizacao, carta de correcao) como historico auditavel
- [ ] Nao bloquear fases 2-4: feature flag e isolamento do modulo

## Contexto

- Triad.IO (fora de escopo v1, futuro): `knowledge/product/scope.md` e `knowledge/product/roadmap.md`
- Benchmark: `docs/requirements/marketup_erp_requisitos.md` (Fiscal)

## Log de implementacao


## Revisao

