---
id: BUG-003
title: Perfil do usuario nao abre como deep link em /dashboard/profile
status: done
type: bug
agent: fullstack
priority: high
phase: 16
created: 2026-05-13
updated: 2026-05-13
related_task: TASK-089
---

## Problema

Durante a validacao da TASK-089, a pagina de perfil foi implementada, mas a rota direta `http://localhost:5300/dashboard/profile` retornava 404 no host antes da recompilacao/rebuild da imagem web. A rota base do dashboard e outras paginas do app continuavam funcionando, mas este deep link nao abria a tela de perfil.

## Impacto

O usuario nao conseguia acessar o perfil por URL direta, o que quebrava o criterio de aceite de acessibilidade da pagina.

## Critérios de aceite

- [x] `/dashboard/profile` responde corretamente como rota navegavel do dashboard.
- [x] A pagina de perfil continua acessivel pelo menu do avatar.
- [x] Build/testes continuam passando.
- [x] Validacao no browser confirma navegação sem 404.

## Delegação

Bug reportado pelo @pm e delegado para @fullstack em 2026-05-13. Execucao autonoma conforme knowledge/conventions/agents.md.
