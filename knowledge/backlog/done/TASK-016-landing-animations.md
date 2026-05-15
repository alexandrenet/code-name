---
id: TASK-016
title: Landing page — animações de entrada, scroll e micro-interações
status: done
agent: ux-designer
priority: high
created: 2026-05-13
updated: 2026-05-12
depends_on: TASK-015
---

## Objetivo

Transformar a landing page estática em uma experiência animada e impactante. Animações devem ser sutis, performáticas e respeitar `prefers-reduced-motion`.

## Animações a implementar

### 1. Hero — entrada dramática
- Headline: fade-up com stagger (título entra primeiro, subtítulo 150ms depois, CTAs 300ms depois)
- Background gradient animado: movimento suave e contínuo (keyframes)
- Elemento visual do hero (ícone/mockup): scale-in com leve bounce

### 2. Scroll-triggered (Intersection Observer)
- Feature cards: entrada em cascade (cada card com delay de 100ms entre eles)
- How It Works steps: slide-in da esquerda para direita em sequência
- CTA section: fade-in ao entrar no viewport

### 3. Micro-interações
- CTAs: hover com elevação (translateY -3px + shadow com cor brand)
- Feature cards: hover com border luminoso (glow sutil na cor brand)
- Nav header: background blur ao rolar (backdrop-filter)
- Floating label no header ao scroll: shrink com transição

### 4. Loading / performance
- Animações via CSS `@keyframes` + classes JS — sem libs externas
- `prefers-reduced-motion: reduce` → todas as animações desabilitadas

## Arquivo CSS

Criar `src/Triad.Io.Site/wwwroot/css/animations.css` e importar em `site.css`.

## Definition of Done
- [x] Hero anima na entrada da página
- [x] Scroll animations funcionando via IntersectionObserver
- [x] Micro-interações em CTAs e cards
- [x] `prefers-reduced-motion` respeitado
- [x] Log preenchido e task movida para done/

## Log de implementação

**Data:** 2026-05-12
**Agente:** ux-designer

### Arquivos criados
- `src/Triad.Io.Site/wwwroot/css/animations.css` — keyframes, scroll states, hover e header scroll
- `src/Triad.Io.Site/wwwroot/js/animations.js` — IntersectionObserver + header scroll handler

### Arquivos modificados
- `src/Triad.Io.Site/wwwroot/css/site.css` — adicionado `@import url('./animations.css')` após tokens; removidas regras duplicadas de `feature-card:hover` e `btn-hero-primary:hover` para evitar conflito de especificidade
- `src/Triad.Io.Site/Pages/Index.cshtml` — adicionadas classes de animação:
  - Hero: `.hero__tag`, `.hero__title`, `.hero__subtitle` animam por CSS keyframes; `.hero__cta` recebeu alias `hero-ctas`; `.hero__visual` recebeu `hero-visual`
  - Feature cards: `anim-ready anim-delay-1/2/3`
  - Steps (How It Works): `anim-ready anim-delay-1/2/3`
  - CTA band: `anim-ready`
- `src/Triad.Io.Site/Pages/Shared/_Layout.cshtml` — adicionado `<script src="~/js/animations.js">` antes do `</body>`

### Decisões de design
- Gradiente do hero estendido para incluir `--color-accent-600` como quarto stop, criando transição azul petróleo → laranja suave animada continuamente com `gradientShift` (10s ease infinite)
- `prefers-reduced-motion` colocado no topo do arquivo com `!important` como camada de segurança absoluta
- Regras de `feature-card` e `btn-hero-primary` refatoradas no `site.css` para não conflitar com `animations.css` (que é importado depois e contém as definições canônicas de transição e hover)
- Hero usa nomes de classe semânticos do BEM (`.hero__title`, `.hero__subtitle`, etc.) diretamente como seletores de animação — sem classes extras no HTML do hero para manter legibilidade
- IntersectionObserver com `threshold: 0.15` e `rootMargin: 0px 0px -40px 0px` para animar apenas quando elementos estão realmente visíveis, evitando triggers acidentais
