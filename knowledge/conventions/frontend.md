# Convenções — Frontend (Razor / Bootstrap / JS)

## Estrutura

```
src/Triad.Io.Web/
  Views/
    Account/        ← login, registro, senha, termos
    Dashboard/      ← chat, home, segurança, assinatura
    Shared/         ← _Layout.cshtml, _Error.cshtml, partials
  ViewModels/       ← dados tipados para as views
  wwwroot/
    css/site.css    ← CSS customizado (mínimo)
    js/site.js      ← JavaScript customizado
  Resources/        ← arquivos RESX (pt-BR, en, es)
```

## Razor Views

- Sempre usar `@localizer["ChaveDeTexto"]` — NUNCA texto hardcoded em qualquer idioma
- ViewModels tipados para toda view que recebe dados
- Partials para componentes reutilizáveis
- `TempData` para mensagens de sucesso/erro entre redirects

## Localização

- Chaves de texto: PascalCase descritivo (ex: `LoginTitle`, `EmailRequiredError`)
- Sempre adicionar nos 3 arquivos RESX: `SharedResource.resx`, `SharedResource.pt-BR.resx`, `SharedResource.es.resx`
- `SharedResource.resx` é o fallback em inglês

## Session

Chaves de sessão padrão:
- `access_token` — JWT do usuário
- `role` — papel do usuário
- `tenant_prefix` — prefixo do tenant
- `preferred_region` — região preferida
- `chat_history_{agentId}` — histórico do chat (JSON, max 60 mensagens)

## CSS

- Mobile-first
- Usar utilitários Bootstrap 5 sempre que possível
- CSS custom apenas para casos que Bootstrap não cobre
- Variáveis CSS para cores de marca (`--triad-primary`, etc.)
- Sem CSS inline nas views

## JavaScript

- Vanilla JS puro — sem jQuery, sem frameworks
- `fetch()` para chamadas AJAX
- Sem `eval()` ou construção dinâmica de HTML com dados não sanitizados
- Event listeners via `addEventListener` (sem `onclick` inline)
- Erros sempre logados no console em desenvolvimento

## Bootstrap

- Usar componentes oficiais (cards, modais, toasts, alerts)
- Grid: `container > row > col-*`
- Breakpoints: mobile-first (`col-12 col-md-6`)

## Chat

- Histórico renderizado client-side a partir do JSON em session
- Quick replies como botões `<button data-action="..." data-payload="...">` 
- Confirmação two-stage: exibir proposta → botões Aprovar/Reprovar
- Timestamps em UTC, formatados client-side via `Intl.DateTimeFormat`
