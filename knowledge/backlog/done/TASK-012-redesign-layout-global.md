---
id: TASK-012
title: Redesign do layout global — _Layout.cshtml, topbar, navegação, shell
status: done
agent: ux-designer
priority: high
created: 2026-05-12
updated: 2026-05-12
depends_on: TASK-011
---

## Objetivo

Redesenhar o shell global da aplicação Web (`_Layout.cshtml` + `layout.css`) com visual profissional, mobile-first e acessível.

## Problemas atuais

- Topbar sem identidade visual forte — brand tímido, nav plana
- Sem sidebar (toda navegação horizontal, não escala)
- Language picker funcional mas visualmente inconsistente
- Container de conteúdo apenas `container py-4` — sem grid de layout
- Sem dark mode preparação nos tokens
- Nenhum `focus-visible` explícito

## Escopo

### `_Layout.cshtml`
- Topbar repaginada: logo com ícone, nav com active state, avatar/user menu
- Estrutura `<div class="shell">` com sidebar colapsável para futuro
- Language picker com estilos vindos de `components.css`
- Botão de logout com estilo de danger outline
- `<main>` com `class="page-content"` no lugar de `container py-4`
- `focus-visible` em todos os elementos interativos via CSS

### `layout.css`
- `.shell` — flex container full-height
- `.shell-topbar` — altura fixa 56px, tokens de cor e sombra
- `.shell-sidebar` — preparado mas oculto por padrão (para futuro)
- `.page-content` — padding responsivo, max-width configurável
- Breakpoints mobile-first

### Acessibilidade
- `<nav aria-label="principal">` na navegação
- `aria-current="page"` no link ativo (via Razor `@(ViewData["ActivePage"]...)`)
- Contraste mínimo 4.5:1 em todos os textos do topbar

## Resultado esperado

Layout global redesenhado, visualmente coeso com os tokens, funcionando em mobile e desktop.

## Definition of Done

- [x] `_Layout.cshtml` atualizado
- [x] `layout.css` criado/atualizado com tokens
- [x] Mobile funcional (topbar adaptada, nav oculta em <768px)
- [x] `aria-label` e `aria-current` implementados
- [x] Nenhum valor hardcoded de cor/espaçamento
- [x] Log preenchido nesta task antes de mover para done/

## Log de implementação

**Data:** 2026-05-12
**Agente:** ux-designer

### Arquivos modificados

| Arquivo | Ação |
|---|---|
| `src/Triad.Io.Web/Views/Shared/_Layout.cshtml` | Reescrito — nova estrutura shell, topbar, top-nav com active state, skip-link, brand com ícone |
| `src/Triad.Io.Web/wwwroot/css/layout.css` | Reescrito — todos os componentes usando tokens exclusivamente |
| `src/Triad.Io.Web/Controllers/DashboardController.cs` | Adicionado `ViewData["ActivePage"]` em Index, Security, Subscription e Chat (GET) |
| `src/Triad.Io.Web/Resources/SharedResource.resx` | Adicionado `Navigation` = "Navigation" |
| `src/Triad.Io.Web/Resources/SharedResource.pt-BR.resx` | Adicionado `Navigation` = "Navegação" |
| `src/Triad.Io.Web/Resources/SharedResource.es.resx` | Adicionado `Navigation` = "Navegación" |

### Decisões de design

- **Skip link**: posicionado como primeiro elemento dentro de `<body>`, torna-se visível ao receber foco — WCAG 2.4.1.
- **Topbar sticky**: `position: sticky; top: 0; z-index: var(--z-sticky)` — mantém nav sempre acessível sem scroll.
- **Brand com ícone `bi-layers`**: identidade visual mais forte sem dependência de imagem externa.
- **Top-nav oculta em mobile (<768px)**: marcada `display: none` com comentário explícito de menu hamburger futuro.
- **Logout `btn-outline-danger`**: sinaliza ação destrutiva com cor semântica (`--color-danger`).
- **Todos os interativos têm `focus-visible`**: brand, top-nav-link, logout-btn, tile — satisfaz WCAG 2.4.7.
- **`topbar-right` renomeado para `topbar-end`**: nome mais semântico e alinhado com design system (start/end).
- **`page-content` com `max-width: 1280px; margin: 0 auto`**: centraliza conteúdo em telas largas sem depender do Bootstrap container.
- **`Navigation` key adicionada ao resx**: usada em `aria-label` do `<nav>`, traduzida nos três idiomas (en/pt-BR/es).
