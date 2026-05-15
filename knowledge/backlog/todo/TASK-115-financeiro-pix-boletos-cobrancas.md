---
id: TASK-115
title: Financeiro - PIX/boletos/cobrancas (integracao bancaria)
status: todo
agent: backend-dev
priority: low
phase: 19
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Adicionar uma camada de integracao financeira (quando aplicavel) para geracao/gestao de cobrancas (PIX, boletos) e registro de recebimentos no ERP.

## Criterios de aceite

- [ ] Estruturar modelo de "cobranca" (invoice/cobranca) vinculada a contas a receber
- [ ] Criar adaptador/abstracao de provedor para integracao bancaria (sem fixar provedor no dominio)
- [ ] Fluxo: criar cobranca -> obter payload (qr code/linha digitavel) -> registrar pagamento/confirmacao
- [ ] Webhook de confirmacao (quando houver) com validacao e idempotencia
- [ ] Atualizar status da conta a receber automaticamente quando confirmado
- [ ] Feature flag por plano (Pro/Enterprise) e permissoes

## Contexto

- Benchmark: `docs/requirements/marketup_erp_requisitos.md` (Conta Digital PJ/PIX/boletos/cobrancas)
- Triad.IO: `docs/requirements/triad_io_requisitos.md` (Paridade Desejavel)
- Observacao: escolha de provedor deve ficar como decisao tecnica (evitar lock-in cedo)

## Log de implementacao


## Revisao

