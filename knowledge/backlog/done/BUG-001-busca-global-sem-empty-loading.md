---
id: BUG-001
title: Busca global não evidencia estado vazio/carregamento
status: done
type: bug
agent: fullstack
priority: medium
phase: 16
created: 2026-05-13
updated: 2026-05-13
related_task: TASK-090
---

## Problema

Durante a validação visual da TASK-090, a busca global aparece no AppBar e não gera erro no console, mas dois critérios de aceite não ficaram evidentes na UI:

- Consulta sem resultados não mostrou a mensagem `Search_NoResults`.
- Estado de carregamento com indicador dentro do campo não estava habilitado.

## Impacto

O usuário não recebe feedback claro enquanto a busca consulta a API nem quando a consulta retorna vazia.

## Critérios de aceite

- [x] `MudAutocomplete<SearchResultItem>` exibe progresso durante a busca.
- [x] Busca sem resultados exibe a mensagem localizada `Search_NoResults`.
- [x] Correção mantém debounce de 300ms e navegação por seleção.
- [x] Build/testes continuam passando.
- [x] Validação no browser não apresenta erro de console.

## Delegação

Bug reportado pelo @pm e delegado para @fullstack em 2026-05-13. Execução autônoma conforme knowledge/conventions/agents.md.
## Fechamento

Resolvido por @fullstack em 2026-05-13. A busca no dashboard executa a API e mostra `Nenhum resultado encontrado` para consulta sem retorno.