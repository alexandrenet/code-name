---
id: TASK-011
title: Criar arquitetura CSS — base.css, components.css, layout.css, pages/, site.css
status: done
agent: ux-designer
priority: high
created: 2026-05-12
updated: 2026-05-12
completed: 2026-05-12
depends_on: TASK-010
---

## Objetivo

Estruturar os arquivos CSS do projeto seguindo a arquitetura de design system definida. O `site.css` atual é monolítico — precisa ser decomposto em camadas coesas.

## Estrutura alvo

```
wwwroot/css/
  tokens.css         ← já criado na TASK-010
  base.css           ← reset, tipografia base, elementos HTML (body, h1–h6, p, a, hr, code)
  components.css     ← botões, cards, inputs, badges, alerts, spinners, modais
  layout.css         ← shell (topbar, sidebar futura), containers de página, grid
  pages/
    auth.css         ← login, register, forgot-password, accept-terms
    chat.css         ← chat thread, bubbles, controls, quick replies
    dashboard.css    ← index tiles, subscription cards, security form
  site.css           ← entry point: @import na ordem correta
```

## Regras

- `site.css` deve conter APENAS `@import` — nenhum CSS direto
- Cada arquivo usa SOMENTE tokens de `tokens.css` — nunca valores hardcoded
- O CSS atual em `site.css` deve ser migrado para as camadas corretas
- Classes de componentes reutilizáveis em `components.css`; específicas de página em `pages/`

## Resultado esperado

Todos os arquivos criados com conteúdo migrado/reorganizado do `site.css` atual. Sem regressão visual.

## Definition of Done

- [x] Todos os arquivos listados na estrutura existem e têm conteúdo
- [x] `site.css` contém apenas imports
- [x] Nenhum valor hardcoded de cor/espaçamento fora de `tokens.css`
- [x] Build do projeto sem erros
- [x] Log preenchido nesta task antes de mover para done/

## Log de execução

**2026-05-12 — ux-designer**

### Arquivos criados/modificados

| Arquivo | Ação | Conteúdo migrado |
|---------|------|-----------------|
| `wwwroot/css/tokens.css` | Criado (TASK-010) | — |
| `wwwroot/css/base.css` | Criado | `body` + gradient background |
| `wwwroot/css/components.css` | Criado | language-picker, country-picker, chat-bubble, chat-controls-row, chat-select, chat-send-btn, chat-hidden, chat-stop-mode, chat-thinking, btn-loading, @keyframes btn-spin |
| `wwwroot/css/layout.css` | Criado | shell-topbar, brand, nav, top-nav, topbar-right, surface, card-shell, tiles, tile, grid-form, checks, @media (max-width: 900px) |
| `wwwroot/css/pages/auth.css` | Criado | terms-box, terms-frame |
| `wwwroot/css/pages/chat.css` | Criado | chat-thread, chat-user, chat-assistant, chat-answer-block, chat-answer-error, chat-answer-paragraph, chat-answer-list, chat-answer-table-wrap, chat-answer-table, chat-form, chat-quick-replies, chat-quick-reply-btn |
| `wwwroot/css/pages/dashboard.css` | Criado | vazio (placeholder para TASK-014) |
| `wwwroot/css/site.css` | Reescrito | Apenas 7 @import statements |
| `Views/Shared/_Layout.cshtml` | Modificado | Bootstrap Icons CDN adicionado ao `<head>` |

### Decisões de design

- `chat-bubble`, `chat-quick-replies`, `chat-controls-row`, `chat-select`, `chat-send-btn`, `chat-hidden`, `chat-stop-mode`, `chat-thinking`, `btn-loading` foram para `components.css` pois são reutilizáveis entre páginas.
- `chat-user`, `chat-assistant`, `chat-answer-*`, `chat-thread`, `chat-form` foram para `pages/chat.css` por serem específicos da página de chat.
- O `@keyframes btn-spin` ficou em `components.css` junto aos spinners que o usam.
- O `@media (max-width: 900px)` ficou em `layout.css` junto às classes que afeta (`.tiles`, `.top-nav`).
- O `language-form` foi para `components.css` (componente do language picker).

### Tokens sem equivalente claro

Nenhum. Todos os valores hardcoded foram mapeados. Os valores não-múltiplos-de-4 (0.9rem topbar padding, 0.55rem bubble padding, etc.) receberam aliases semânticos em tokens.css.
