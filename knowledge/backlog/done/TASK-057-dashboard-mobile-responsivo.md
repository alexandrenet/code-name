---
id: TASK-057
title: Dashboard mobile-first responsivo
status: done
agent: frontend-dev
priority: medium
phase: 9
created: 2026-05-12
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Revisar e otimizar todas as páginas existentes para dispositivos mobile (< 600px).
Foco em NavMenu colapsável, cards em coluna única, tabelas com scroll horizontal.

## Frontend

### NavMenu — modo mobile

Em `MainLayout.razor`: usar `MudDrawer` com `@bind-Open="_drawerOpen"` condicionado a
`Breakpoint.SmAndDown`. Botão hamburguer na AppBar:
```razor
<MudIconButton Icon="@Icons.Material.Filled.Menu"
               OnClick="@(() => _drawerOpen = !_drawerOpen)"
               Class="d-flex d-sm-none" />
```

### Cards responsivos

Em todas as páginas que usam `MudGrid`:
- Garantir `xs="12"` em todos os `MudItem` para mobile
- Cards de métricas: `xs="12" sm="6" md="3"` para layout 1→2→4 colunas

### Tabelas mobile

Para `MudDataGrid` e `MudSimpleTable` em páginas de listagem:
- Adicionar `Style="overflow-x: auto"` no container
- Em mobile: ocultar colunas secundárias com `Class="d-none d-sm-table-cell"`

### Páginas a revisar

1. `ErpDashboardPage.razor` — cards e tabela top produtos
2. `CrmDashboardPage.razor` — cards e tabela recente
3. `OrdersPage.razor` — MudDataGrid com colunas opcionais
4. `ContactsPage.razor` — MudDataGrid
5. `ExecutiveDashboardPage.razor` — 5 cards

### CSS

Adicionar em `site.css`:
```css
@media (max-width: 600px) {
    .mud-data-grid th, .mud-data-grid td { font-size: 0.75rem; padding: 4px 8px; }
    .mud-table-cell { white-space: nowrap; }
}
```

## Critérios de aceite
- [ ] NavMenu usa MudDrawer com breakpoint em mobile
- [ ] Botão hamburguer visível apenas em mobile
- [ ] Todos os MudGrid têm xs="12" nos MudItem
- [ ] Tabelas com overflow-x: auto em mobile
- [ ] CSS media query adicionado
- [ ] Viewport correto no App.razor (já deve ter)

## Dependências
- Todas as páginas do dashboard devem existir
