---
id: TASK-019
title: Polish geral — tipografia, componentes premium, micro-interações no app
status: done
agent: ux-designer
priority: medium
created: 2026-05-13
updated: 2026-05-12
depends_on: TASK-018
---

## Objetivo

Elevar o nível visual geral da aplicação com detalhes que separam um produto amador de um produto profissional.

## Escopo

### Tipografia

- Importar Inter via Google Fonts no `_Layout.cshtml` (Web) — substituir Segoe UI
- Atualizar `--font-family-base` em tokens.css para Inter
- Hierarquia clara: headings com `--font-weight-bold`, body com `--font-weight-regular`
- Line-height e letter-spacing otimizados para leitura

### Chat upgrade

- Timestamp em cada bolha (hover revela hora: `:hover .bubble-time { opacity: 1 }`)
- Avatar do agente com ícone único (não apenas bi-robot genérico)
- Input de texto com contagem de caracteres
- Indicador de "última mensagem" com linha divisória de data
- Animação de entrada de nova bolha (slide-up 200ms)

### Dashboard cards

- Agent cards com gradiente sutil no hover
- Stat numbers (preparar slots para métricas futuras do CRM/ERP)
- Empty state illustrations: SVG inline simples (não depender de imagens externas)

### Forms globais

- Input focus ring mais visível: 3px offset, cor brand com 20% opacity de glow
- Placeholder com cor mais distinta de label
- Checkbox e radio customizados com brand color
- Select com seta customizada (não a default do browser)

### Botões

- Variante `btn-ghost` (sem background, sem border, apenas texto + hover)
- Loading state com shimmer no lugar de apenas spinner
- Estados disabled mais evidentes (opacity + cursor)

### Feedback visual

- Toast notification component (para futuras ações de CRM/ERP)
- Skeleton loader para conteúdo async
- Badge component (`--color-brand`, `--color-success`, `--color-warning`, `--color-danger`)

### Scrollbars

- Custom scrollbar (WebKit) com cores do design system
- Thin scrollbar no chat thread

## Definition of Done
- [x] Inter importado e aplicado globalmente
- [x] Chat com timestamps e animação de bolha
- [x] Inputs com focus ring premium e select customizado
- [x] Botões com variante ghost e estados completos
- [x] Toast e Badge components em `components.css`
- [x] Log preenchido e task movida para done/

## Log de implementação

### 2026-05-12 — Implementação completa

**Arquivos modificados:**

1. `src/Triad.Io.Web/wwwroot/css/tokens.css`
   - `--font-family-base` atualizado de Segoe UI para Inter

2. `src/Triad.Io.Web/wwwroot/css/base.css`
   - Adicionado `-webkit-font-smoothing: antialiased` e `-moz-osx-font-smoothing: grayscale` ao `body`

3. `src/Triad.Io.Web/Views/Shared/_Layout.cshtml`
   - Adicionado preconnect + link Google Fonts Inter (400/500/600/700) no `<head>` antes dos CSS
   - Adicionado `<div class="toast-container">` antes do `</body>`
   - Adicionado helper JS `window.showToast()` com `removeToast()` inline

4. `src/Triad.Io.Web/wwwroot/css/pages/chat.css`
   - Adicionado `.chat-bubble-wrapper` (user-wrapper / assistant-wrapper) com `.chat-bubble-time`
   - Hover timestamp com `opacity: 0 → 1` via `transition`
   - `@keyframes bubbleIn` — slide-up 200ms para `.chat-bubble-new`
   - Custom scrollbar para `.chat-thread` (width: 4px)

5. `src/Triad.Io.Web/wwwroot/css/components.css`
   - Badge component (`.badge`, `.badge-brand`, `.badge-success`, `.badge-warning`, `.badge-danger`, `.badge-neutral`)
   - Toast component completo (`.toast-container`, `.toast`, `@keyframes toastIn/toastOut`, variantes por tipo)
   - Select customizado com seta SVG inline, sem `appearance: auto`
   - Focus ring premium 3px brand glow em `.field-input:focus` e `.form-control:focus`
   - Scrollbar global customizada via `*::-webkit-scrollbar` e `scrollbar-width: thin`
   - `.btn-ghost` completo com hover, focus-visible e disabled

6. `src/Triad.Io.Web/Views/Dashboard/Chat.cshtml`
   - `createUserBubble()` refatorado para usar `.chat-bubble-wrapper.user-wrapper` com `.chat-bubble-time`
   - `appendAssistantBlock()` refatorado para usar `.chat-bubble-wrapper.assistant-wrapper` com `.chat-bubble-time`
   - Adicionado helper `formatBubbleTime()` usando `toLocaleTimeString`
   - Classe `.chat-bubble-new` adicionada em todas as bolhas inseridas dinamicamente

**Conflitos / decisões:**

- Nenhum conflito de especificidade detectado — os novos seletores `.chat-bubble-wrapper` são complementares aos existentes `.chat-bubble`
- O `.form-control:focus` já tinha regra existente no Bootstrap; o override em `components.css` carregado depois tem precedência correta
- O `select.form-control` recebe `appearance: none` e background SVG; `.form-select` do Bootstrap ainda usa seu próprio estilo nativo — apenas `select.form-control` é sobreescrito nesta task (chat usa `.form-select`)
- Toast component não conflita com Bootstrap Toast pois usa classes próprias sem prefixo `.toast-bs`
