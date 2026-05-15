---
id: TASK-091
title: Redesign visual inspirado no n8n (dark theme, Inter, sidebar contrastante)
status: done
agent: frontend-dev
priority: high
phase: 17
created: 2026-05-13
updated: 2026-05-13
---

## Objetivo

Redesenhar o visual do Triad.IO inspirado no estilo do n8n.io: dark theme como padrÃ£o, sidebar escura contrastante com o conteÃºdo, tipografia Inter, cores primÃ¡rias refinadas, cards com bordas sutis e dot grid no background do content area.

## Escopo

### 1. `TriadTheme.cs` â€” nova dark palette completa

- Background principal: `#101014`
- Surface (cards/papers): `#1c1c28`
- Sidebar/Drawer: `#16161f`
- AppBar: `#16161f`
- Cor primÃ¡ria: `#FF6D5A` (laranja n8n)
- Cor secundÃ¡ria: `#9B8FFF` (roxo suave)
- Texto primÃ¡rio: `#F0F0F4`
- Texto secundÃ¡rio: `#888899`
- Borda sutil: `#2a2a3d`
- Border radius: 10px
- Input background: `#1e1e2e`

### 2. Fonte Inter

- Adicionar `<link>` no `_Layout.cshtml` ou `_Host.cshtml` para Google Fonts Inter (weights 400, 500, 600, 700)
- Aplicar `font-family: 'Inter', sans-serif` globalmente via CSS

### 3. `site.css` â€” overrides e dot grid

- Dot grid sutil no `.mud-main-content` background usando `radial-gradient`
- Override de `MudPaper` para borda `1px solid #2a2a3d`
- Override de `MudTextField`/`MudSelect` com background `#1e1e2e`
- Scrollbar customizada (dark, fina)
- Transition suave nos hovers de cards e botÃµes

### 4. `MainLayout.razor` â€” layout refinado

- AppBar mais slim (Dense=true ou altura manual reduzida)
- Drawer com background `#16161f`, sem elevation, borda direita sutil
- NavLinks com hover em `#FF6D5A` com fundo levemente highlighted
- Separadores de seÃ§Ã£o no NavMenu
- Logo/tÃ­tulo com tipografia mais refinada

### 5. Manter funcionalidade intacta

- Dark mode toggle pode ser simplificado (tema Ãºnico dark como padrÃ£o)
- ThemeService mantido para white-label (cor primÃ¡ria customizÃ¡vel por tenant)
- Todos os componentes existentes devem continuar funcionando

## CritÃ©rios de aceite

- [ ] Dashboard carrega com dark theme como padrÃ£o
- [ ] Sidebar escura contrastando com Ã¡rea de conteÃºdo levemente diferenciada
- [ ] Tipografia Inter em toda a aplicaÃ§Ã£o
- [ ] Dot grid visÃ­vel (sutil) no background do content area
- [ ] Cards com borda `1px solid #2a2a3d` e background `#1c1c28`
- [ ] Cor primÃ¡ria laranja `#FF6D5A` em botÃµes, links e badges
- [ ] Inputs com fundo `#1e1e2e`
- [ ] Todas as pÃ¡ginas existentes funcionando sem quebras visuais
- [ ] i18n nÃ£o afetada

## ReferÃªncias

- n8n Design System: https://github.com/n8n-io/n8n/tree/master/packages/design-system
- Paleta de cores: inspecionar https://n8n.io (DevTools)
- Fonte Inter: https://fonts.google.com/specimen/Inter

## Delegação

Delegado pelo @pm para @frontend-dev em 2026-05-13. Execução autônoma conforme knowledge/conventions/agents.md.

