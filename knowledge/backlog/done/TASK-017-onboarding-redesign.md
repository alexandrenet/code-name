---
id: TASK-017
title: Redesign do onboarding — wizard multi-step com progress indicator e UX premium
status: done
agent: ux-designer
priority: high
created: 2026-05-13
updated: 2026-05-13
depends_on: TASK-012
---

## Objetivo

O fluxo de cadastro atual (Register → ActivateCode → AcceptTerms → SetupPassword) é uma sequência de páginas isoladas. Transformar em uma experiência de wizard coesa e guiada, com senso de progresso e identidade visual forte.

## Redesign

### Estrutura do wizard

```
┌─────────────────────────────────────────────┐
│  [Logo]                    Passo 1 de 4     │
│  ━━━━━━━━━━░░░░░░░░░░░░░░  ████░░░░░░░░     │ ← progress bar animada
├─────────────────────────────────────────────┤
│                                             │
│         [Ícone grande animado]              │
│         Título do passo atual               │
│         Subtítulo explicativo               │
│                                             │
│         [Formulário do passo]               │
│                                             │
│  [← Voltar]              [Continuar →]      │
└─────────────────────────────────────────────┘
```

### Layout de duas colunas em desktop

- **Coluna esquerda (40%)**: painel de marca — gradiente, logo grande, benefícios em lista, quote/tagline
- **Coluna direita (60%)**: wizard com steps

### Passos e ícones

1. **Conta** (`bi-person-plus`) — Nome, email, empresa, país
2. **Verificação** (`bi-shield-check`) — Código de ativação enviado por email
3. **Termos** (`bi-file-text`) — Aceitar termos de uso
4. **Senha** (`bi-lock`) — Definir senha

### Micro-interações

- Progress bar preenche com transição 400ms ao avançar
- Ícone do passo: scale-in ao trocar de step
- Ao submeter: botão vira spinner, depois checkmark verde antes de avançar
- Erro: shake animation no card

### CSS

- Criar `pages/onboarding.css`
- Classe `.wizard-layout` com two-column split
- `.wizard-panel-brand` com gradiente e ilustração
- `.wizard-step-indicator` com steps numerados e progress bar
- `.wizard-body` com animação de slide entre steps (apenas CSS — sem JS de SPA)

### Restrições

- Manter toda lógica Razor/server-side existente — cada step é uma view separada
- A sensação de wizard vem do CSS e do `progress step X de Y` no header
- Não recriar como SPA — funciona com form posts normais

## Definition of Done
- [x] Layout two-column em desktop (brand + wizard)
- [x] Progress indicator mostrando passo atual
- [x] Mobile: layout single-column, painel de marca colapsado no topo
- [x] Animações de transição e micro-interações implementadas
- [x] Log preenchido e task movida para done/

## Log de implementação

**Data:** 2026-05-12
**Agente:** ux-designer

### Arquivos criados
- `src/Triad.Io.Web/wwwroot/css/pages/onboarding.css` — layout wizard, brand panel, progress bar, step card, responsividade

### Arquivos modificados
- `src/Triad.Io.Web/wwwroot/css/site.css` — import de `pages/onboarding.css` adicionado
- `src/Triad.Io.Web/Views/Account/Register.cshtml` — estrutura wizard (step 1/4, ícone bi-person-plus)
- `src/Triad.Io.Web/Views/Account/ActivateCode.cshtml` — estrutura wizard (step 2/4 activation, step 1/2 reset, ícone bi-shield-check)
- `src/Triad.Io.Web/Views/Account/AcceptTerms.cshtml` — estrutura wizard com `.wizard-card--wide` (step 3/4, ícone bi-file-text)
- `src/Triad.Io.Web/Views/Account/SetupPassword.cshtml` — estrutura wizard (step 4/4 activation, step 2/2 reset, ícone bi-lock)
- `src/Triad.Io.Web/Resources/SharedResource.resx` — chaves: WizardTagline, WizardBenefitsLabel, WizardBenefit1-3, StepX, Registration
- `src/Triad.Io.Web/Resources/SharedResource.pt-BR.resx` — mesmas chaves em PT-BR
- `src/Triad.Io.Web/Resources/SharedResource.es.resx` — mesmas chaves em ES

### Decisões de design
- `color-mix` usado para misturar brand com accent no gradiente do painel (substituindo `--color-orange-600` não existente no token system, usando `--color-accent-600`)
- Flow reset (ForgotPassword → ActivateCode → SetupPassword) usa wizard mas com total de 2 passos, evitando confusão com o fluxo de registro
- `.wizard-card--wide` (max-width: 720px) aplicado apenas no AcceptTerms para acomodar o iframe dos termos
- Login e ForgotPassword mantêm `auth-page / auth-card` — não pertencem ao fluxo wizard
