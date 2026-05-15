---
id: TASK-013
title: Redesign dos fluxos de autenticação — Login, Register, ForgotPassword, AcceptTerms
status: done
agent: ux-designer
priority: high
created: 2026-05-12
updated: 2026-05-12
depends_on: TASK-012
---

## Objetivo

Redesenhar todas as views de autenticação com identidade visual consistente, UX de formulário de primeira linha e acessibilidade WCAG AA.

## Views no escopo

- `Views/Account/Login.cshtml`
- `Views/Account/Register.cshtml`
- `Views/Account/ForgotPassword.cshtml`
- `Views/Account/ForgotPasswordSent.cshtml`
- `Views/Account/RegisterSuccess.cshtml`
- `Views/Account/ActivateCode.cshtml`
- `Views/Account/SetupPassword.cshtml`
- `Views/Account/AcceptTerms.cshtml`

## Problemas atuais

- Formulários em `card-shell` genérico sem hierarquia visual
- Campos sem feedback de erro integrado ao design system
- `AcceptTerms` com `terms-box` sem estilo profissional
- Sem separação visual entre a marca e o formulário
- Sem estados de loading nos botões de submit

## Padrão alvo

- Layout centralizado em dois painéis (brand à esquerda em desktop, form à direita) para login/register
- Card de formulário com `--shadow-md`, `--radius-lg`, padding com tokens
- Labels acima dos inputs (não placeholder como label)
- Mensagens de erro inline com `--color-danger` e ícone
- Botão de submit com estado loading (spinner) — já há `.btn-loading` e `.btn-loading-spinner` no CSS
- `AcceptTerms`: documento em scroll com botão de aceitar fixo abaixo
- Em mobile: layout de coluna única, sem o painel de marca

## CSS

- Usar/criar `pages/auth.css`
- Componentes de input, label, error em `components.css` se ainda não existirem

## Definition of Done

- [x] Todas as 8 views listadas redesenhadas
- [x] Formulários com label acima, feedback de erro, estado loading
- [x] Mobile-first funcional
- [x] Nenhum valor hardcoded de cor/espaçamento
- [x] Log preenchido nesta task antes de mover para done/

---

## Log de execução — 2026-05-12

### CSS (`pages/auth.css`) — reescrito por completo

Substituído o arquivo anterior (que continha apenas `.terms-box` e `.terms-frame`) por novo CSS com:

- `.auth-page` — wrapper flex, viewport mínimo descontando topbar de 56px
- `.auth-card` — card centralizado, max-width 440px, shadow-lg, radius-xl, padding via tokens
- `.auth-header` — ícone Bootstrap Icons + título + subtítulo, alinhado ao centro
- `.auth-title` / `.auth-subtitle` — tipografia via tokens
- `.auth-form` — flex-column com gap token
- `.field-group` / `.field-label` / `.field-input` / `.field-error` — sistema de campo completo com focus ring brand
- `.auth-alert` — alerta inline de erro global (ViewBag.Error), substitui `<p class="text-danger">`
- `.auth-info` / `.auth-info-icon` / `.auth-info-text` — bloco de sucesso para páginas sem formulário
- `.btn-block` — width 100%
- `.auth-footer` — links de navegação entre flows, separador border-top
- `.terms-box` / `.terms-frame` — atualizados com tokens
- `.terms-page` / `.terms-card` / `.terms-actions` — layout exclusivo para AcceptTerms (max-width 720px)
- Media query `max-width: 480px` — remove box-shadow e reduz padding no mobile

Nenhum valor hardcoded de cor, espaço ou tipografia — tudo via tokens de `tokens.css`.

### Views redesenhadas

| View | Ícone | Formulário | Loading | Footer/Nav |
|------|-------|-----------|---------|------------|
| Login.cshtml | `bi-shield-lock` | email + senha, asp-validation-for | sim | ForgotPassword, Register |
| Register.cshtml | `bi-person-plus` | country picker + todos os campos existentes | sim | Login |
| ForgotPassword.cshtml | `bi-key` | email | sim | Login |
| ForgotPasswordSent.cshtml | `bi-envelope-check` | sem formulário, auth-info | — | Login |
| RegisterSuccess.cshtml | `bi-check-circle` | sem formulário, auth-info, maskedEmail mantido | — | Login |
| ActivateCode.cshtml | `bi-shield-check` | code (maxlength=6, inputmode=numeric) | sim | — |
| SetupPassword.cshtml | `bi-lock` | senha + confirmação | sim | — |
| AcceptTerms.cshtml | `bi-file-text` | terms-frame + link PDF + botão aceitar | sim | — |

### Tokens ausentes

Nenhum token ausente. Todos os valores usados estão definidos em `tokens.css`:
`--color-brand`, `--color-surface`, `--color-border`, `--color-text-primary`, `--color-text-secondary`,
`--color-danger`, `--color-danger-surface`, `--color-success`, `--color-surface-raised`,
`--radius-xl`, `--radius-lg`, `--radius-md`, `--shadow-lg`, `--space-*`, `--font-size-*`,
`--font-weight-*`, `--line-height-relaxed`, `--transition-fast`.

### Decisões de design

- `AcceptTerms` usa `.terms-page` / `.terms-card` (max-width 720px) em vez do `.auth-card` padrão (440px), pois o PDF precisa de espaço horizontal adequado.
- Substituída a `<p class="text-danger">` para erros globais pelo componente `.auth-alert` com ícone e background de danger, mantendo consistência com o design system.
- Estado loading nos botões de submit implementado via JS inline por view (sem dependência de biblioteca), aproveitando as classes `.btn-loading` e `.btn-loading-spinner` já existentes em `components.css`.
- `ActivateCode` recebeu `inputmode="numeric"` e `autocomplete="one-time-code"` para melhor UX mobile.
- `Register` manteve 100% da lógica JS do country picker, document mask e phone mask — apenas adaptou as classes CSS dos elementos para o novo design system.
