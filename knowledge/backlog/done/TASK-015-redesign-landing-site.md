---
id: TASK-015
title: Redesign da landing page — Triad.Io.Site
status: done
agent: ux-designer
priority: medium
created: 2026-05-12
updated: 2026-05-12
depends_on: TASK-010
---

## Objetivo

Redesenhar a landing page pública do Triad.IO (`Triad.Io.Site`) com identidade de produto, seções de marketing e CTA claros.

## Contexto

O projeto `Triad.Io.Site` é o site público (landing page). Atualmente não tem views definidas ou tem views básicas. Este é o ponto de entrada público do produto.

## Escopo

- Verificar a estrutura atual do projeto Triad.Io.Site
- Se houver `_Layout.cshtml`, redesenhar com os mesmos tokens de `Triad.Io.Web`
- Criar ou redesenhar a home page com seções:
  - **Hero**: headline, subheadline, CTA principal ("Começar grátis"), imagem/mockup
  - **Features**: 3 a 4 cards de benefício do produto
  - **How it works**: passos numerados ou timeline
  - **CTA final**: faixa com chamada e botão
  - **Footer**: links, copyright, idioma

## Referência de tokens

Os mesmos tokens criados na TASK-010 devem ser copiados ou referenciados. Se o Site for um projeto separado, criar `wwwroot/css/tokens.css` espelhado.

## Nota

Se o projeto Triad.Io.Site estiver vazio/incompleto, documentar o estado encontrado e criar a estrutura mínima necessária. Não inventar funcionalidade que não existe.

---

## Log de execução — 2026-05-12

### Estado encontrado

O projeto `Triad.Io.Site` é uma aplicação **Razor Pages** (não MVC), diferente de `Triad.Io.Web` (MVC). Tinha estrutura básica funcional mas com problemas:

- `_Layout.cshtml`: funcional, mas sem Bootstrap Icons; carregava Bootstrap 5 local (lib/); sem `tokens.css`
- `wwwroot/css/site.css`: CSS monolítico com ~127 linhas usando variáveis locais hardcoded (`--bg`, `--ink`, `--panel`, `--accent`, `--deep`) — incompatível com o design system
- `Pages/Index.cshtml`: tinha Hero, mas sem seções Features, How It Works e CTA Final
- `Resources/`: 3 arquivos resx (EN, PT-BR, ES) existentes com strings parciais. Nenhuma das novas chaves estava presente.
- `Pages/Shared/_Layout.cshtml.css`: CSS obsoleto scoped com valores hardcoded

### Decisão sobre localização

O projeto **já usa localização via IStringLocalizer e arquivos .resx** (PT-BR, EN, ES). Portanto todas as strings da landing foram adicionadas nos 3 arquivos resx, seguindo o padrão existente. Nenhum texto hardcoded foi adicionado às views.

### Decisão sobre Bootstrap Icons

O projeto carregava Bootstrap 5 local (via `lib/`). Foram adicionados CDN do Bootstrap 5.3.3 e Bootstrap Icons 1.11.3 no `_Layout.cshtml` com integridade SRI. O `lib/bootstrap` local foi mantido intacto (não removido) para não quebrar pipeline de build.

### Arquivos criados

| Arquivo | Ação |
|---------|------|
| `src/Triad.Io.Site/wwwroot/css/tokens.css` | CRIADO — espelho exato de `Triad.Io.Web/wwwroot/css/tokens.css` (TASK-010) |
| `src/Triad.Io.Site/wwwroot/css/site.css` | REDESENHADO — entry point com `@import url('tokens.css')` + todos os estilos via custom properties |
| `src/Triad.Io.Site/Pages/Shared/_Layout.cshtml` | REDESENHADO — header com logo + login + lang switch; footer com links e copyright; CDN Bootstrap Icons |
| `src/Triad.Io.Site/Pages/Shared/_Layout.cshtml.css` | LIMPO — esvaziado (CSS migrado para site.css) |
| `src/Triad.Io.Site/Pages/Index.cshtml` | REDESENHADO — 4 seções: Hero, Features (3 cards), How It Works (3 passos), CTA Final |
| `src/Triad.Io.Site/Resources/SharedResource.resx` | ATUALIZADO — +18 novas chaves (EN) |
| `src/Triad.Io.Site/Resources/SharedResource.pt-BR.resx` | ATUALIZADO — +18 novas chaves (PT-BR) |
| `src/Triad.Io.Site/Resources/SharedResource.es.resx` | ATUALIZADO — +18 novas chaves (ES) |

### Seções implementadas

1. **Hero** — gradient brand, headline/subheadline, CTA "Começar grátis" + "Saiba mais", mockup visual com bi-robot
2. **Features** (3 cards) — bi-robot / bi-clock-history / bi-translate com títulos e descrições
3. **How It Works** (3 passos) — bi-search / bi-chat-dots / bi-graph-up-arrow com numeração
4. **CTA Final** — faixa com background brand, título, subtítulo, botão "Criar conta grátis"
5. **Footer** (no layout) — brand, tagline, links, copyright, seleção de idioma

### Regras CSS seguidas

- 100% via `var(--color-*)`, `var(--space-*)`, `var(--font-*)`, `var(--radius-*)`, `var(--shadow-*)`, `var(--transition-*)` — zero valores hardcoded
- Mobile-first: base 1 coluna, breakpoint 640px (2 colunas), breakpoint 900px (3 colunas / hero 2 colunas)
- `focus-visible` em todos os elementos interativos
- `aria-label` em ícones sem texto visível
- Sem `!important`

## Definition of Done

- [x] Estado atual do Triad.Io.Site documentado no log desta task
- [x] Landing page redesenhada (estrutura completa criada com 4 seções)
- [x] Tokens compartilhados — `tokens.css` espelhado corretamente
- [x] Mobile-first funcional
- [x] Log preenchido nesta task antes de mover para done/
