# Revisão UX — TASK-010 a TASK-015

**Data:** 2026-05-12  
**Revisor:** @reviewer  
**Escopo:** Design system do zero (tokens, CSS decomposto, _Layout, views de auth, dashboard e landing page)

---

## VEREDICTO FINAL (pós-correção): APROVADO — ciclo UX completo ✓

---

## VEREDICTO INICIAL: REPROVADO — 7 issues (3 bloqueadores, 4 observações)

---

## Issues

### BLOQUEADOR-01 — Formulários de auth sem token CSRF
**Arquivos:** `Views/Account/Login.cshtml:24`, `Views/Account/ForgotPassword.cshtml:25`, `Views/Account/SetupPassword.cshtml:26`, `Views/Account/ActivateCode.cshtml:26`, `Views/Account/AcceptTerms.cshtml:35`

Nenhum dos formulários POST das views de autenticação possui `@Html.AntiForgeryToken()` explícito nem o atributo `asp-antiforgery="true"`. O ASP.NET Core injeta o token automaticamente em `<form>` com Tag Helpers (`asp-controller` / `asp-action`), mas as views de auth **não usam Tag Helper de rota** no elemento `<form>` — usam apenas `method="post"`. Sem Tag Helper de rota no `<form>`, o anti-forgery automático não é aplicado.

**Exemplo afetado:** `Login.cshtml` linha 24:
```html
<form method="post" class="auth-form" id="loginForm">
```
Ausência de `asp-action`, `asp-controller` ou `@Html.AntiForgeryToken()` dentro do `<form>`.

**Exceções corretas:** `AcceptTerms.cshtml` linha 36 usa `asp-for` em inputs mas o `<form>` também não tem Tag Helper de rota.

**Correção esperada:** Adicionar `asp-action="Login"` (ou equivalente por view) no elemento `<form>`, ou inserir `@Html.AntiForgeryToken()` dentro de cada formulário.

**Severidade:** BLOQUEADOR

---

### BLOQUEADOR-02 — Requisição de imagens externas não aprovadas em Register.cshtml
**Arquivo:** `Views/Account/Register.cshtml:392, 426`

O JS inline do country picker carrega bandeiras de `https://flagcdn.com/w40/{code}.png` — domínio externo que não estava na lista de CDNs aprovados. O `_Layout.cshtml` usa apenas `cdn.jsdelivr.net` para Bootstrap/Bootstrap Icons, e imagens de bandeiras locais (`~/img/flags/*.svg`). O `flagcdn.com` introduz dependência de disponibilidade externa e risco de CSP.

```js
flag.src = `https://flagcdn.com/w40/${code.toLowerCase()}.png`;
```

**Nota:** As bandeiras do language picker (`br.svg`, `us.svg`, `es.svg`) continuam corretamente em `~/img/flags/`. O problema é exclusivo do country picker de registro.

**Correção esperada:** Hospedar as bandeiras dos países localmente ou usar emoji via `codeToFlag()` (já implementado como fallback) sem a tag `<img>`.

**Severidade:** BLOQUEADOR

---

### BLOQUEADOR-03 — Hardcode de cor em `components.css`
**Arquivo:** `src/Triad.Io.Web/wwwroot/css/components.css:248`

```css
.chat-thinking-spinner {
  border: 2px solid rgba(111, 101, 85, 0.3);   /* <- hardcode */
  border-top-color: var(--color-chat-thinking);
```

O valor `rgba(111, 101, 85, 0.3)` é a cor `--color-neutral-600` (`#6f6555`) com opacidade 30%, mas está hardcoded em vez de usar o token. Isso quebra a consistência de tokens — qualquer mudança no neutral-600 não reflete nesse spinner.

**Token correto:** `color-mix(in srgb, var(--color-neutral-600) 30%, transparent)` ou criar token `--color-chat-thinking-track`.

**Severidade:** BLOQUEADOR (viola convenção central do design system)

---

### OBSERVAÇÃO-01 — `language-picker-toggle` sem `focus-visible`
**Arquivo:** `src/Triad.Io.Web/wwwroot/css/components.css`

O botão `.language-picker-toggle` e os itens `.language-picker-item` não possuem regras `focus-visible`. São elementos interativos acionados por teclado (tab + enter) mas sem indicador visual de foco explícito. Os demais elementos interativos (brand, top-nav-link, logout-btn, tile, chat-send-btn) têm `focus-visible` definido.

**Severidade:** OBSERVAÇÃO

---

### OBSERVAÇÃO-02 — Texto hardcoded em inglês em `Subscription.cshtml` e `Security.cshtml`
**Arquivo:** `Views/Dashboard/Subscription.cshtml:16`, `Views/Dashboard/Security.cshtml:16-20`

```html
<!-- Subscription.cshtml -->
<p>After the 30-day trial, select Basic, Pro or Enterprise plan in this area.</p>

<!-- Security.cshtml -->
<ul>
    <li>Invite users</li>
    <li>Define profiles and permissions</li>
    <li>Review session and access history</li>
</ul>
```

Textos em inglês sem `@localizer[]`. Inconsistente com o restante do projeto, que usa `@L["key"]` para todo texto visível ao usuário.

**Severidade:** OBSERVAÇÃO

---

### OBSERVAÇÃO-03 — `layout.css` contém valores pixel hardcoded não-tokenizados
**Arquivo:** `src/Triad.Io.Web/wwwroot/css/layout.css:44, 164, 177, 226`

```css
height: 56px;           /* topbar — já existe como token implícito via --size-chat-thread-h mas não para topbar */
max-width: 1280px;      /* page-content */
padding: 1.2rem;        /* .surface e .card-shell */
gap: 0.55rem;           /* .grid-form */
```

Os valores `1.2rem`, `0.55rem`, `1280px` e `56px` aparecem diretamente no layout sem token correspondente em `tokens.css`. O próprio arquivo `tokens.css` define `--size-chat-thread-h` e outros aliases mas não cobre esses valores. A convenção do design system exige que todos os valores de layout referenciem tokens.

**Severidade:** OBSERVAÇÃO

---

### OBSERVAÇÃO-04 — `chat-agent-status` sem `aria-hidden` no ícone de status online
**Arquivo:** `Views/Dashboard/Chat.cshtml:173`

```html
<span class="chat-agent-status"><i class="bi bi-circle-fill"></i> Online</span>
```

O ícone `bi-circle-fill` é decorativo (o texto "Online" já comunica o status) mas não possui `aria-hidden="true"`. Padrão inconsistente com todos os outros ícones decorativos na mesma view e no `_Layout.cshtml`.

**Severidade:** OBSERVAÇÃO

---

## Itens verificados e APROVADOS

| Item | Status |
|---|---|
| `site.css` (Triad.Io.Web) — apenas 7 `@import` na ordem correta | OK |
| `skip-link` presente em `_Layout.cshtml` linha 20 | OK |
| `aria-label` na nav principal (`_Layout.cshtml` linha 31) | OK |
| `aria-current="page"` nos links ativos | OK |
| Ícones decorativos com `aria-hidden="true"` (layout, dashboard, auth) | OK (exceto OBSERVAÇÃO-04) |
| `focus-visible` em brand, top-nav-link, logout-btn, tile, agent-card, chat-send-btn | OK |
| `body` com gradient via tokens em `base.css` | OK |
| `layout.css` — cores todas via `var(--...)` | OK |
| `auth.css` — cores todas via `var(--...)` | OK |
| `chat.css` — cores todas via `var(--...)` | OK |
| `dashboard.css` — cores todas via `var(--...)` | OK |
| `site.css` (Triad.Io.Site) — hardcodes de glassmorphism hero com `rgba()` justificados | OK (valores de transparência sem equivalente semântico em token) |
| Nenhum `url()` CSS externo não aprovado | OK |
| Nenhum JS inline injetado além do existente | OK |
| `Chat.cshtml` — `#chatThread`, `#chatEmpty`, `.chat-bubble`, `.chat-thinking`, `.chat-hidden`, quick-replies preservados | OK |
| `Register.cshtml` — country picker, campos de documento/telefone, hidden fields preservados | OK |
| `_Layout.cshtml` — language picker JS e form de logout mantidos | OK |
| `ViewData["ActivePage"]` definido nos 4 actions do DashboardController | OK |
| Bootstrap e Bootstrap Icons via CDN aprovados — presentes nos dois projetos | OK |
| CDN Bootstrap no `Triad.Io.Site` com `integrity` SRI | OK |

---

## Ações necessárias antes de aprovação

1. **[BLOQUEADOR-01]** Adicionar Tag Helper de rota ou `@Html.AntiForgeryToken()` em todos os formulários POST de auth.
2. **[BLOQUEADOR-02]** Substituir `flagcdn.com` por bandeiras locais ou emoji Unicode no country picker de `Register.cshtml`.
3. **[BLOQUEADOR-03]** Substituir `rgba(111, 101, 85, 0.3)` em `components.css:248` por referência a token.

---

## Verificação pós-correção — 2026-05-12

**Revisor:** @reviewer

| # | Issue | Verificação | Status |
|---|---|---|---|
| B-01 | CSRF em forms de auth | `Login.cshtml:24`, `ForgotPassword.cshtml:25`, `SetupPassword.cshtml:26`, `ActivateCode.cshtml:26`, `AcceptTerms.cshtml:35` — todos com `asp-controller` + `asp-action` | CORRIGIDO |
| B-02 | CDN externo no country picker | `flagcdn.com` removido; `buildCountryButton` e `updateCountryToggleLabel` usam `<span class="country-flag-emoji">` com `codeToFlag()` | CORRIGIDO |
| B-03 | Hardcode em components.css | `components.css:260` — `color-mix(in srgb, var(--color-neutral-600) 30%, transparent)` | CORRIGIDO |
| OBS-01 | focus-visible no language picker | `components.css:68-71` — `.language-picker-toggle:focus-visible, .language-picker-item:focus-visible { outline: 2px solid var(--color-brand); }` | CORRIGIDO |
| OBS-02 | Hardcode em Subscription.cshtml e Security.cshtml | Views usando `@L["SubscriptionTrialInfo"]`, `@L["SecurityInviteUsers"]`, `@L["SecurityDefineProfiles"]`, `@L["SecurityReviewHistory"]`; chaves presentes nos 3 arquivos resx (en, pt-BR, es) | CORRIGIDO |
| OBS-03 | Valores pixel hardcoded em layout.css | `tokens.css:244-247` define `--space-surface-pad`, `--space-form-gap`, `--size-topbar-height`, `--size-content-max-w`; `layout.css` usa os tokens em todos os pontos | CORRIGIDO |
| OBS-04 | aria-hidden no ícone de status em Chat.cshtml | `Chat.cshtml:173` — `<i class="bi bi-circle-fill" aria-hidden="true">` | CORRIGIDO |

**Resultado:** Todos os 3 bloqueadores e 4 observações corrigidos. **APROVADO — ciclo UX completo.**
