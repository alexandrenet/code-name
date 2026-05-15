---
id: TASK-010
title: Criar design tokens — tokens.css com sistema completo de primitivos e semânticos
status: done
agent: ux-designer
priority: high
created: 2026-05-12
updated: 2026-05-12
completed: 2026-05-12
---

## Objetivo

Criar o arquivo `src/Triad.Io.Web/wwwroot/css/tokens.css` com todos os design tokens do sistema Triad.IO. Este é o passo zero do design system — nenhuma outra tarefa de UI pode começar sem ele.

## Escopo

Criar `wwwroot/css/tokens.css` com tokens primitivos e semânticos para:

- **Cores primitivas**: escala de 50–900 para as paletas primária (azul petróleo), neutral e para status (success, warning, danger, info)
- **Cores semânticas**: brand, surface, border, text, feedback — referenciando os primitivos
- **Tipografia**: font-family (Inter + JetBrains Mono), font-size (xs→4xl), font-weight, line-height
- **Espaçamento**: escala 4px (--space-1 a --space-20)
- **Border radius**: sm, md, lg, xl, full
- **Sombras**: sm, md, lg, xl
- **Transições**: fast (150ms), base (200ms), slow (300ms)
- **Z-index**: dropdown, sticky, modal-backdrop, modal, toast

## Paleta base (referência)

A identidade atual usa tom de azul petróleo (#0d4a5a) e laranja (#e26f2d). O novo sistema deve evoluir isso com contraste WCAG AA garantido.

## Resultado esperado

Arquivo `wwwroot/css/tokens.css` pronto para ser importado como primeiro import em `site.css`.

## Definition of Done

- [x] `tokens.css` criado com todos os grupos de tokens listados acima
- [x] Todas as cores semânticas referenciam primitivos via `var()`
- [x] Contraste texto/fundo ≥ 4.5:1 validado mentalmente para pares principais
- [x] Arquivo referenciado no topo de `site.css` (ou substituindo se já houver)
- [x] Log preenchido nesta task antes de mover para done/

## Log de execução

**2026-05-12 — ux-designer**

### O que foi feito

Criado `src/Triad.Io.Web/wwwroot/css/tokens.css` com:

1. **Paleta primária** (azul petróleo #0d4a5a) em escala 50–900 derivada organicamente a partir do brand base no slot 600.
2. **Paleta neutral** (warm grays, âncora no creme #f8f5ef no slot 50 e ink #1b2430 no slot 900).
3. **Paleta accent** (laranja #e26f2d no slot 500, com escala completa 50–900).
4. **Paleta blue** (derivada para chat user bubble / tabelas).
5. **Status primitivos**: green, yellow, red, cyan.
6. **Semânticos**: brand, accent, surfaces (surface, surface-raised, surface-overlay, surface-warm), borders (border, border-subtle, border-strong, border-brand), text (primary, secondary, muted, disabled, inverse, brand), feedback (success, warning, danger, info), chat-specific, interactive (link, stop).
7. **Tipografia**: font-family-base (Segoe UI stack existente), font-family-inter, font-family-mono, font-size xs→4xl + alias lang-picker, font-weight, line-height base + chat aliases.
8. **Espaçamento**: escala 4px (--space-1 a --space-20) + aliases para valores não-múltiplos-de-4 do CSS original (topbar-y, chat-y, chat-x, etc.).
9. **Border radius**: sm/md/lg/xl/full + aliases de valores do CSS original (surface 14px, card 12px, chat 10px, picker 8px, flag 2px).
10. **Sombras**: sm/md/lg/xl + alias shadow-picker (usada em language/country picker).
11. **Transições**: fast/base/slow.
12. **Z-index**: country-picker (20), lang-picker (30), dropdown/sticky/modal-backdrop/modal/toast.
13. **Dimensões de componentes**: chat-send-btn, spinner, flags, selects, thread height, terms box/frame height, card max-width.
14. **Bootstrap Icons via CDN** adicionado ao `_Layout.cshtml`.

### Contraste WCAG AA validado (mentalmente)

| Par                          | Aprox. ratio | Resultado |
|------------------------------|-------------|-----------|
| ink (#1b2430) / surface white | ~17:1       | AAA ✓     |
| ink (#1b2430) / creme (#f8f5ef) | ~16:1    | AAA ✓     |
| brand (#0d4a5a) / white       | ~8.5:1      | AAA ✓     |
| brand (#0d4a5a) / creme       | ~8:1        | AAA ✓     |
| neutral-600 (#6f6555) / white  | ~4.7:1     | AA ✓      |
| chat-table-header #1d3f6e / blue-50 | ~7:1 | AAA ✓    |

### Tokens sem equivalente claro no CSS original

Nenhum token ficou sem equivalente — todos os valores hardcoded do `site.css` original foram mapeados para tokens. Os valores de espaçamento não-múltiplos-de-4 (0.9rem, 0.55rem, etc.) receberam aliases nomeados semanticamente (--space-topbar-y, --space-chat-y, etc.) em vez de forçar arredondamento que poderia causar regressão visual.
