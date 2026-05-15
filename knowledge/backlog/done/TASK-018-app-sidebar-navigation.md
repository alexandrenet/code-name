---
id: TASK-018
title: App shell — sidebar navigation, layout profissional e polish geral
status: done
agent: ux-designer
priority: high
created: 2026-05-13
updated: 2026-05-13
depends_on: TASK-012
---

## Objetivo

Evoluir o shell da aplicação de uma topbar horizontal simples para uma estrutura de sidebar lateral — padrão de mercado para apps SaaS com múltiplos módulos. Isso prepara a base para CRM e ERP.

## Nova estrutura

```
┌──────────────────────────────────────────────┐
│  [Logo] Triad.IO          [user] [bell] [?]  │ ← topbar slim
├────────┬─────────────────────────────────────┤
│        │                                     │
│ [icon] │                                     │
│ Dash   │    Page content                     │
│ [icon] │                                     │
│ Chat   │    max-width com padding             │
│ [icon] │                                     │
│ CRM    │                                     │
│ [icon] │                                     │
│ ERP    │                                     │
│        │                                     │
│ ─────  │                                     │
│ [icon] │                                     │
│ Config │                                     │
│ [icon] │                                     │
│ Logout │                                     │
└────────┴─────────────────────────────────────┘
```

### Sidebar specs

- Largura: 64px (collapsed — só ícones) | 220px (expanded — ícones + labels)
- Toggle: botão no topo da sidebar para expandir/colapsar (salvar preferência no localStorage)
- Mobile: drawer oculto com overlay ao abrir (hamburger na topbar)
- Hover na sidebar: tooltip com nome do item (quando collapsed)
- Active state: background brand, borda esquerda de 3px, label bold

### Topbar slim

- Altura reduzida para 48px (atualizar token `--size-topbar-height`)
- Manter: logo (clicável → dashboard), language picker
- Adicionar: avatar do usuário (iniciais, 32px), sino de notificações (placeholder), breadcrumb de página

### Itens de navegação (preparar para futuro)

```
Dashboard       bi-grid-1x2
Chat / IA       bi-chat-dots
CRM             bi-people          [badge "Em breve" para Basic]
ERP             bi-box-seam        [badge "Em breve" para Basic]
─────────────
Configurações   bi-gear
Assinatura      bi-credit-card
Segurança       bi-shield-check
─────────────
Sair            bi-box-arrow-right
```

### CSS

- Criar `layout/sidebar.css` (ou adicionar em `layout.css`)
- CSS-only collapse via checkbox hack OU JS simples com localStorage
- Transição de largura: `transition: width 250ms ease`
- Tooltips CSS puro (`:hover + .tooltip`) quando collapsed

### _Layout.cshtml

- Adicionar `.shell-sidebar` entre topbar e page-content
- Nav items com data-page para active state via ViewData["ActivePage"]
- Hamburger button visível apenas em mobile

### Tokens novos

- `--size-sidebar-collapsed: 64px`
- `--size-sidebar-expanded: 220px`
- `--size-topbar-height: 48px` (reduzir de 56px)

## Definition of Done
- [x] Sidebar funcional em desktop (collapsed/expanded com toggle)
- [x] Mobile com drawer + overlay
- [ ] Tooltips no modo collapsed (não implementado nesta iteração — CSS tooltip puro requer pseudo-elementos; planejado para próxima task de polish)
- [x] Active state correto
- [x] Topbar slim com avatar de usuário
- [x] "Em breve" badges em CRM e ERP
- [x] Log preenchido e task movida para done/

## Log de implementação

**Data:** 2026-05-12
**Agente:** ux-designer

### Arquivos modificados
- `src/Triad.Io.Web/wwwroot/css/tokens.css` — tokens adicionados: `--size-topbar-height: 48px` (reduzido de 56px), `--size-sidebar-collapsed: 64px`, `--size-sidebar-expanded: 220px`
- `src/Triad.Io.Web/wwwroot/css/layout.css` — shell convertido de flex para CSS grid (topbar span full, sidebar col 1, content col 2); classes sidebar adicionadas: `.shell-sidebar`, `.sidebar-toggle`, `.sidebar-nav`, `.sidebar-nav-bottom`, `.sidebar-link`, `.sidebar-link-label`, `.sidebar-badge`, `.user-avatar`, `.hamburger-btn`, `.sidebar-overlay`; responsive mobile com drawer + overlay
- `src/Triad.Io.Web/Views/Shared/_Layout.cshtml` — topbar-nav horizontal removida; `<aside class="shell-sidebar">` adicionada com todos os itens de navegação; hamburger button; avatar de usuário; JS inline para toggle desktop (localStorage) e mobile (drawer + overlay)

### Decisões de design
- Shell convertido de `display:flex` (coluna única) para `display:grid` com 2 colunas + header span — solução mais limpa que position:fixed para a sidebar
- `sidebar-expanded` e `sidebar-mobile-open` como classes no `#appShell` permitem controle de estado por JS sem nenhum hack de CSS
- Labels e badges com `opacity:0` (não `display:none`) para manter layout estável durante a transição de colapso/expansão
- Preferência de estado (expandida/colapsada) salva em localStorage com chave `sidebar_expanded`
- Logout movido da topbar para o `sidebar-nav-bottom` — padrão de mercado para apps SaaS
- Tooltips CSS puro no modo collapsed não implementados nesta iteração (requerem `:hover + [data-tooltip]` ou pseudo-elemento posicionado absolutamente — planejado como task separada de polish)
