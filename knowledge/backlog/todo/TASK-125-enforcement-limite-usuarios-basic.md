---
id: TASK-125
title: Enforcement do limite de usuarios no plano Basic (convites e criacao)
status: todo
agent: backend-dev
priority: high
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Garantir que o requisito de plano Basic (max 3 usuarios) seja aplicado no backend de forma centralizada e consistente, especialmente nos fluxos de convite/gestao de equipe.

## Criterios de aceite

- [ ] Convite/criacao de usuario no Basic bloqueia acima do limite com HTTP 402 e erro padronizado
- [ ] Resposta inclui cabecalho `X-Upgrade-Required: pro` quando aplicavel
- [ ] O enforcement acontece no servico central (nao apenas no controller)
- [ ] Ha testes cobrindo: dentro do limite, acima do limite, e caminhos alternativos (se existirem)

## Contexto

- Requisito: `docs/requirements/triad_io_requisitos.md` (Basic: ate 3 usuarios)
- Backlog relacionado: `TASK-029-convite-usuarios-gestao-equipe.md`, `BUG-008-claims-role-e-autorizacao-incoerentes.md`

