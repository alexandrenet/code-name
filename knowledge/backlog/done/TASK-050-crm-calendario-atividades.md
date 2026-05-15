---
id: TASK-050
title: CRM — Calendário de atividades e tarefas
status: done
agent: fullstack
priority: medium
phase: 8
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Exibir atividades CRM (calls, meetings, tasks) em uma visualização de calendário mensal.
Permite criar atividades diretamente do calendário e visualizar agenda do dia.

## Backend

Nenhum endpoint novo necessário — usa `/api/crm/activities` já existente (TASK-022).
Adicionar filtro por data: `GET /api/crm/activities?from={date}&to={date}` (parâmetros opcionais).

Atualizar `CrmActivityService.ListAsync` para aceitar `from` e `to` como filtros DateTime?.

## Frontend

### `CalendarPage.razor`
`src/Triad.Io.Web/Components/Pages/Crm/CalendarPage.razor`
Rota: `@page "/dashboard/crm/calendar"`

**Layout:**
- Header: mês/ano atual com botões "< Anterior" e "Próximo >"
- Grid 7x5 de dias do mês (MudGrid ou tabela)
- Cada dia: exibe pills coloridas por tipo (Call=azul, Meeting=verde, Task=laranja)
- Clique no dia: exibe painel lateral com lista de atividades daquele dia
- Botão "Nova atividade" abre o `ActivityDialog` existente pré-preenchido com a data

**Painel do dia:**
- Lista de atividades com hora, tipo e contato vinculado
- Botão de marcar como concluída diretamente no painel

### NavMenu
Adicionar "Calendário" no MudNavGroup CRM após "Atividades" (ou criar link se não existir).

## Critérios de aceite

- [ ] `CrmActivityService.ListAsync` aceita filtros from/to
- [ ] CalendarPage.razor em `/dashboard/crm/calendar`
- [ ] Grid mensal exibe pills por tipo de atividade
- [ ] Clique no dia exibe painel com atividades
- [ ] Botão "Nova atividade" abre dialog com data pré-preenchida
- [ ] Navegação entre meses funciona
- [ ] NavMenu com link "Calendário" no grupo CRM

## Dependências
- TASK-022 (CrmActivityService deve existir)
- TASK-023 (ActivityDialog deve existir para reuso)
