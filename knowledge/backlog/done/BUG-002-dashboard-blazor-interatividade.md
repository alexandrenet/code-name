---
id: BUG-002
title: Dashboard não carrega runtime Blazor interativo em Docker
status: done
type: bug
agent: fullstack
priority: high
phase: 16
created: 2026-05-13
updated: 2026-05-13
related_task: TASK-090
---

## Problema

Durante a validação da busca global, os eventos do layout Blazor não dispararam no dashboard publicado em Docker:

- Toggle de navegação não recolhe o drawer.
- Botão de command palette não abre o diálogo.
- Busca global aceita texto no input, mas não executa eventos Blazor (`TextChanged`/busca).

O endpoint `/_framework/blazor.web.js` retorna 404 no container web, deixando a página renderizada, mas sem circuito interativo.

## Impacto

Bloqueia componentes interativos do dashboard e impede validar a TASK-090 ponta a ponta.

## Critérios de aceite

- [x] Runtime Blazor é carregado no dashboard em Docker.
- [x] Eventos do `MainLayout.razor` disparam no browser.
- [x] Busca global consegue executar debounce e exibir resultados/estado vazio.
- [x] Build/testes continuam passando.

## Delegação

Bug reportado pelo @pm e delegado para @fullstack em 2026-05-13. Execução autônoma conforme knowledge/conventions/agents.md.
## Fechamento

Resolvido por @fullstack em 2026-05-13. A causa era a conexao SignalR de notificacoes apontando para `https://localhost:5001/hubs/notifications` dentro do container, derrubando o circuito Blazor. A URL agora deriva de `Api:BaseUrl` e falhas realtime sao registradas como warning sem matar o dashboard.