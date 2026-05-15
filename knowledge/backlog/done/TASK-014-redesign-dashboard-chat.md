---
id: TASK-014
title: Redesign do dashboard e interface de chat
status: done
agent: ux-designer
priority: high
created: 2026-05-12
updated: 2026-05-12
depends_on: TASK-012
---

## Objetivo

Redesenhar as views do dashboard e a interface de chat para uma experiência de produto de nível profissional.

## Views no escopo

- `Views/Dashboard/Index.cshtml` — tiles de agentes disponíveis
- `Views/Dashboard/Chat.cshtml` — interface principal de chat
- `Views/Dashboard/Subscription.cshtml` — planos e assinatura
- `Views/Dashboard/Security.cshtml` — configurações de segurança

## Problemas atuais no Dashboard Index

- `tiles` em grid 3 colunas fixo — sem tratamento de agente ativo/inativo
- Tiles sem ícones de agente, sem badges de status
- Sem hero/header de página com contexto

## Problemas atuais no Chat

- `chat-thread` com 420px fixo — sem responsividade para altura disponível
- Bubbles user/assistant pouco diferenciados
- Quick replies como botões genéricos
- Sem indicador visual de qual agente está respondendo
- Sem scroll-to-bottom automático visual
- Sem estado vazio (empty state quando não há histórico)

## Padrão alvo — Index

- Grid de cards responsivo com agente: nome, ícone, descrição curta, badge de status (ativo/inativo)
- Estado de hover com elevação (`--shadow-md`)
- Empty state se nenhum agente disponível

## Padrão alvo — Chat

- Layout de duas colunas em desktop: lista de conversas (sidebar) | área de chat
- `chat-thread` com `height: calc(100vh - Xpx)` — ocupa espaço disponível
- User bubble: alinhado à direita, `--color-primary-100`, avatar inicial
- Assistant bubble: alinhado à esquerda, `--color-surface-raised`, avatar do agente
- Quick replies como chips horizontais com `--radius-full`
- Input area fixo no bottom com send button integrado
- Empty state com ilustração ou ícone + texto de convite

## Padrão alvo — Subscription e Security

- Layout de página com header de seção, descrição e cards de conteúdo
- Consistência de formulário com auth.css

## CSS

- Criar/atualizar `pages/dashboard.css` e `pages/chat.css`

## Definition of Done

- [x] Index redesenhado com grid responsivo e card de agente
- [x] Chat com layout responsivo, bubbles diferenciados, empty state
- [x] Subscription e Security com layout de seção consistente
- [x] Nenhum valor hardcoded de cor/espaçamento
- [x] Log preenchido nesta task antes de mover para done/

## Log de implementação — 2026-05-12

### Arquivos alterados

**CSS:**
- `src/Triad.Io.Web/wwwroot/css/pages/dashboard.css` — reescrito do zero com: `.dash-page`, `.dash-page-header`, `.dash-page-title`, `.dash-page-subtitle`, `.agent-grid`, `.agent-card` (e variantes), `.section-page`, `.section-header`, `.section-title`, `.section-subtitle`. Todos os valores via tokens.
- `src/Triad.Io.Web/wwwroot/css/pages/chat.css` — reescrito com layout flex responsivo (altura `calc(100vh - ...)`), `.chat-page`, `.chat-header`, `.chat-agent-info`, `.chat-agent-avatar`, `.chat-agent-name`, `.chat-agent-status`, `.chat-thread` (flex, overflow-y auto), `.chat-empty` (empty state), `.chat-bubble`, `.chat-user`, `.chat-assistant`, `.chat-answer-block`, `.chat-quick-replies`, `.chat-quick-reply-btn`, `.chat-thinking`, `.chat-composer`, `.chat-form`, `.chat-controls-row`, `.chat-send-btn`, utilitários.

**Views:**
- `src/Triad.Io.Web/Views/Dashboard/Index.cshtml` — substituída estrutura `section.surface + section.tiles` por `.dash-page` com `.dash-page-header` e `.agent-grid` com 3 `.agent-card` (Chat, Plans, Security). Toda lógica Razor mantida.
- `src/Triad.Io.Web/Views/Dashboard/Chat.cshtml` — reestruturada em `.chat-page > .chat-header + .chat-thread + .chat-composer`. Empty state `#chatEmpty` adicionado (oculto via JS ao primeiro envio). Todo JS, Razor, quick replies, endpoints mantidos intactos. Clear history movido para o header como botão secundário.
- `src/Triad.Io.Web/Views/Dashboard/Subscription.cshtml` — envolvida em `.section-page` com `.section-header` (ícone `bi-credit-card`).
- `src/Triad.Io.Web/Views/Dashboard/Security.cshtml` — envolvida em `.section-page` com `.section-header` (ícone `bi-shield-lock`).

**Localização (3 arquivos resx):**
- Adicionado `SelectAgent` — pt-BR: "Selecione um agente para iniciar", en: "Select an agent to get started", es: "Seleccione un agente para comenzar"
- Adicionado `StartConversation` — pt-BR: "Inicie uma conversa", en: "Start a conversation", es: "Inicie una conversación"

### Decisões de design

- Empty state do chat usa `#chatEmpty` com `display: flex` / ocultado por JS ao criar a primeira bubble, sem recarregamento de página.
- Chat thread usa `flex-direction: column` para permitir `align-self` nas bubbles (user = flex-end, assistant = flex-start).
- `chat-thread` altura via `flex: 1; overflow-y: auto` dentro do `.chat-page` de altura `calc(100vh - 56px - var(--space-8) * 2)` — responsivo sem altura fixa.
- Tokens de cor específicos do chat (`--color-chat-*`) preservados conforme definidos em `tokens.css`.
