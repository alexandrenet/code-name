# SESSION — Revisão UX Upgrade: TASK-016, TASK-017, TASK-018, TASK-019

**Data:** 2026-05-13
**Revisor:** @reviewer
**Tarefas revisadas:** TASK-016, TASK-017, TASK-018, TASK-019

---

## Resultado: APROVADO COM RESSALVAS

As quatro tasks estão funcionalmente corretas, sem bloqueadores críticos de segurança. Foram encontradas **8 issues não-bloqueadoras** e **2 regressões de token** preexistentes (herdadas de tasks anteriores). A implementação pode ser marcada como concluída após registro das ressalvas como débito técnico.

---

## Issues encontradas

### CRÍTICAS (bloqueadores imediatos)

Nenhuma.

---

### ALTAS (débito técnico — corrigir na próxima sprint)

**[A1] XSS em `window.showToast()` — innerHTML sem sanitização**
- **Arquivo:** `src/Triad.Io.Web/Views/Shared/_Layout.cshtml` linhas 252-253
- **Descrição:** `opts.title`, `opts.message` e `opts.icon` são injetados diretamente via `innerHTML` sem qualquer sanitização. Se qualquer chamador passar dados oriundos do servidor (ex.: erros da API que incluem input do usuário refletido), há risco de XSS stored/reflected.
- **Severidade:** Alta (vetor XSS, ainda que o surface seja limitado ao próprio usuário autenticado neste momento)
- **Correção esperada:** Usar `textContent` para `title` e `message`; para `icon`, validar contra uma whitelist de strings alfanuméricas (ex.: `/^[\w-]+$/`).

```js
// Atual (inseguro):
t.innerHTML = '...<p class="toast-title">' + (opts.title || '') + '</p>...';

// Corrigido:
var titleEl = document.createElement('p');
titleEl.className = 'toast-title';
titleEl.textContent = opts.title || '';
```

---

### MÉDIAS (polish — corrigir em TASK-020 ou sprint dedicado)

**[M1] `sidebar-toggle` com `aria-label` hardcoded em PT (não localizado)**
- **Arquivo:** `src/Triad.Io.Web/Views/Shared/_Layout.cshtml` linha 76
- **Descrição:** `aria-label="Expandir menu"` está hardcoded em português. A aplicação suporta PT-BR, EN e ES. Inconsistente com o padrão de localização via `@L["..."]`.
- **Severidade:** Média (acessibilidade i18n)
- **Correção:** Adicionar chave de localização (ex.: `L["ExpandMenu"]`) e aplicar via `@L["ExpandMenu"]`.

**[M2] Badges "Em breve" hardcoded em PT**
- **Arquivo:** `src/Triad.Io.Web/Views/Shared/_Layout.cshtml` linhas 96 e 101
- **Descrição:** `<span class="sidebar-badge">Em breve</span>` hardcoded em português. Mesma inconsistência com o padrão `@L["..."]`.
- **Severidade:** Média (i18n)
- **Correção:** Usar `@L["ComingSoon"]` com chave nos três `.resx`.

**[M3] `chat.css` usa valor hardcoded `56px` (token antigo, não atualizado)**
- **Arquivo:** `src/Triad.Io.Web/wwwroot/css/pages/chat.css` linha 14
- **Descrição:** `.chat-page { height: calc(100vh - 56px - var(--space-8) * 2); }`. O token `--size-topbar-height` foi reduzido de 56px para 48px na TASK-018. O `chat.css` não foi atualizado — a altura calculada está 8px maior que o correto, causando scroll vertical desnecessário.
- **Severidade:** Média (funcionalidade visual — layout do chat ligeiramente incorreto)
- **Correção:** Substituir `56px` por `var(--size-topbar-height)`.

**[M4] `animations.css` (Site) usa cor hardcoded `#13768a` — fora do token system**
- **Arquivo:** `src/Triad.Io.Site/wwwroot/css/animations.css` linha 127
- **Descrição:** O gradiente animado do hero usa `#13768a` como stop intermediário, valor que não existe como token em `tokens.css` do Site. Viola a regra de design system "usar exclusivamente tokens".
- **Nota:** O mesmo hardcode existe em `site.css` linha 141 (herdado de TASK-015), portanto a TASK-016 não introduziu esta regressão, apenas replicou o padrão existente.
- **Severidade:** Média (consistência do design system)
- **Correção:** Adicionar token intermediário (ex.: `--color-primary-550: #13768a`) em `tokens.css` do Site e referenciar nos dois lugares.

**[M5] `nav role="navigation"` redundante**
- **Arquivo:** `src/Triad.Io.Web/Views/Shared/_Layout.cshtml` linha 80
- **Descrição:** `<nav class="sidebar-nav" role="navigation">` — o elemento `<nav>` já tem role implícito `navigation`. O atributo `role` é redundante e pode confundir screen readers que listam a região duplicada.
- **Severidade:** Baixa/Média (acessibilidade)
- **Correção:** Remover `role="navigation"` do `<nav>`. Manter `aria-label` se necessário para distinguir de outros `<nav>` na página (já existe `aria-label` no `<aside>` pai).

---

### BAIXAS (informacionais / débito técnico menor)

**[B1] `auth.css` também usa `56px` hardcoded (pré-existente, fora do escopo das tasks revisadas)**
- **Arquivo:** `src/Triad.Io.Web/wwwroot/css/pages/auth.css` linhas 12 e 210
- **Descrição:** `min-height: calc(100vh - 56px)` — mesmo problema do M3, mas em `auth.css`, que não foi modificado nas tasks TASK-017 a TASK-019. Listado para rastreamento.
- **Severidade:** Baixa (não introduzido neste ciclo)

**[B2] `sidebar-overlay` usa `rgba(0,0,0,0.4)` hardcoded em vez de token**
- **Arquivo:** `src/Triad.Io.Web/wwwroot/css/layout.css` linha 242
- **Descrição:** Cor hardcoded para o backdrop do drawer mobile. O design system não possui token de overlay escuro, mas a consistência futura seria melhor servida com `--color-overlay-dark: rgba(0,0,0,0.4)`.
- **Severidade:** Baixa (melhoria futura)

**[B3] `skip-link` com texto hardcoded "Pular para conteúdo" (não localizado)**
- **Arquivo:** `src/Triad.Io.Web/Views/Shared/_Layout.cshtml` linha 26
- **Descrição:** `<a href="#main-content" class="skip-link">Pular para conteúdo</a>` não usa `@L["..."]`. Pré-existente (não introduzido neste ciclo), mas aparente nesta revisão.
- **Severidade:** Baixa

---

## Checklist de revisão

### Segurança
- [x] Sidebar: logout usa `<form asp-controller="Account" asp-action="Logout" method="post">` — CSRF protegido via AntiForgery do ASP.NET
- [x] Wizard: todos os forms usam `asp-controller`/`asp-action` corretos
- [x] Wizard: hidden fields (`Mode`, `RegistrationId`, `ResetId`, `ActivationToken`) presentes em todas as views
- [ ] `window.showToast()`: `innerHTML` sem sanitização em `opts.title` e `opts.message` — **issue A1**
- [x] Nenhuma URL externa nova além de Google Fonts e Bootstrap Icons CDN (já aprovados)
- [x] Google Fonts: aparece apenas uma vez no `_Layout.cshtml` do Web — sem duplicata

### Funcionalidade preservada — Chat.cshtml
- [x] `#chatThread` presente
- [x] `#chatEmpty` (`id="chatEmpty"`) presente
- [x] `.chat-hidden` presente e usado corretamente
- [x] `.chat-thinking` presente (construído via JS: `appendThinkingBlock`)
- [x] `.chat-quick-replies` presente (Razor e JS)
- [x] `#agentSelect` — ausente como ID explícito, mas o select `asp-for="AgentId"` é o mesmo elemento; JS usa `new FormData(form)` e não seletores de ID — sem regressão
- [x] `#messageInput` — ID real é `chatMessageInput`; JS usa `getElementById("chatMessageInput")` — consistente
- [x] `#sendBtn` — ID real é `chatSubmitButton`; JS usa `getElementById("chatSubmitButton")` — consistente
- [x] `#stopBtn` — não existe como elemento separado; funcionalidade de stop está no mesmo `chatSubmitButton` com toggle de ícone via `.chat-stop-mode` / `.chat-hidden` — padrão mantido, sem regressão

### CSS consistency
- [x] `onboarding.css`: usa exclusivamente tokens de `tokens.css` — nenhum valor hardcoded encontrado
- [ ] `animations.css` do Site: usa `#13768a` hardcoded (linha 127) — **issue M4**
- [x] `layout.css` sidebar: `overflow:hidden` na `.shell-sidebar` não corta ícones — labels têm `opacity:0` (não `display:none`), ícones têm `flex: 0 0 auto` com tamanho fixo; ícones visíveis no estado colapsado

### Acessibilidade
- [x] Sidebar: `aria-label` no `<aside>` ("Navigation"), `aria-current` nos links ativos
- [x] Sidebar: `aria-expanded` no toggle e hamburger, atualizados via JS
- [ ] Sidebar: `aria-label="Expandir menu"` hardcoded em PT — **issue M1**
- [ ] Sidebar: `nav role="navigation"` redundante — **issue M5**
- [x] Wizard: progress bar com label textual legível (`StepX, currentStep, totalSteps`)
- [x] Wizard: ícones com `aria-hidden="true"` em todos os casos
- [x] Toast container: `aria-live="polite"` presente (linha 245 do `_Layout.cshtml`)

### Build
- [x] `_Layout.cshtml` (Web): Google Fonts aparece uma única vez (linhas 18-20)
- [x] `_Layout.cshtml` (Web): Bootstrap CSS e JS sem duplicata
- [x] `site.css` (Web): `onboarding.css` importado corretamente na ordem
- [x] `site.css` (Site): `animations.css` importado corretamente
- [x] `animations.js` incluso no `_Layout.cshtml` do Site (linha 76, antes do `</body>`)

---

## Resumo de débitos para próxima sprint

| ID | Arquivo | Severidade | Descrição resumida |
|----|---------|------------|---------------------|
| A1 | `_Layout.cshtml` L252-253 | Alta | XSS em showToast: innerHTML com dados não sanitizados |
| M1 | `_Layout.cshtml` L76 | Média | aria-label sidebar-toggle hardcoded em PT |
| M2 | `_Layout.cshtml` L96,101 | Média | "Em breve" não localizado |
| M3 | `chat.css` L14 | Média | 56px hardcoded — deve ser var(--size-topbar-height) |
| M4 | `animations.css` L127 | Média | #13768a fora do token system |
| M5 | `_Layout.cshtml` L80 | Baixa | nav role="navigation" redundante |
| B1 | `auth.css` L12,210 | Baixa | 56px pré-existente (fora deste ciclo) |
| B2 | `layout.css` L242 | Baixa | rgba(0,0,0,0.4) sem token |
| B3 | `_Layout.cshtml` L26 | Baixa | skip-link não localizado (pré-existente) |
