---
id: TASK-040
title: PWA e instalação mobile
status: done
agent: frontend-dev
priority: low
phase: 5
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Transformar o Triad.IO em uma Progressive Web App (PWA) instalável em dispositivos móveis e desktop. Inclui `manifest.json`, service worker com cache de shell assets, fallback offline, meta tags de iOS e prompt de instalação via `MudSnackbar`.

## Frontend (somente)

Escopo: `src/Triad.Io.Web` (dashboard app Blazor Server).

### `manifest.json`

Arquivo: `src/Triad.Io.Web/wwwroot/manifest.json`

```json
{
  "name": "Triad.IO",
  "short_name": "Triad",
  "description": "CRM e ERP integrados com IA",
  "theme_color": "#0d4a5a",
  "background_color": "#f8f5ef",
  "display": "standalone",
  "start_url": "/dashboard",
  "scope": "/",
  "icons": [
    {
      "src": "/icons/icon-192.svg",
      "sizes": "192x192",
      "type": "image/svg+xml",
      "purpose": "any maskable"
    },
    {
      "src": "/icons/icon-512.svg",
      "sizes": "512x512",
      "type": "image/svg+xml",
      "purpose": "any maskable"
    }
  ]
}
```

### Ícones SVG placeholder

Criar `src/Triad.Io.Web/wwwroot/icons/icon-192.svg` e `icon-512.svg` com SVG simples representando o logo Triad (círculo com letra "T" centralizada, cores do tema).

### Service worker `sw.js`

Arquivo: `src/Triad.Io.Web/wwwroot/sw.js`

```javascript
const CACHE_NAME = 'triad-shell-v1';
const SHELL_ASSETS = [
  '/',
  '/css/app.css',
  '/css/site.css',
  '/_framework/blazor.server.js',
  '/offline.html'
];

self.addEventListener('install', event => {
  event.waitUntil(
    caches.open(CACHE_NAME).then(cache => cache.addAll(SHELL_ASSETS))
  );
  self.skipWaiting();
});

self.addEventListener('activate', event => {
  event.waitUntil(
    caches.keys().then(keys =>
      Promise.all(keys.filter(k => k !== CACHE_NAME).map(k => caches.delete(k)))
    )
  );
  self.clients.claim();
});

self.addEventListener('fetch', event => {
  if (event.request.mode === 'navigate') {
    event.respondWith(
      fetch(event.request).catch(() => caches.match('/offline.html'))
    );
  }
});
```

### Página offline

Arquivo: `src/Triad.Io.Web/wwwroot/offline.html` — página HTML estática simples com mensagem "Você está offline. Verifique sua conexão e tente novamente." e link para recarregar.

### Registro do service worker

Arquivo: `src/Triad.Io.Web/wwwroot/js/pwa.js`

```javascript
if ('serviceWorker' in navigator) {
  window.addEventListener('load', () => {
    navigator.serviceWorker.register('/sw.js');
  });
}

let deferredPrompt = null;

window.addEventListener('beforeinstallprompt', (e) => {
  e.preventDefault();
  deferredPrompt = e;
  DotNet.invokeMethodAsync('Triad.Io.Web', 'OnInstallPromptAvailable');
});

window.triggerInstallPrompt = async () => {
  if (deferredPrompt) {
    deferredPrompt.prompt();
    await deferredPrompt.userChoice;
    deferredPrompt = null;
  }
};
```

### `App.razor` — meta tags e referências

Arquivo: `src/Triad.Io.Web/Components/App.razor`

Adicionar no `<head>`:
```html
<!-- PWA -->
<link rel="manifest" href="/manifest.json" />
<meta name="theme-color" content="#0d4a5a" />

<!-- iOS -->
<meta name="apple-mobile-web-app-capable" content="yes" />
<meta name="apple-mobile-web-app-status-bar-style" content="default" />
<meta name="apple-mobile-web-app-title" content="Triad.IO" />
<link rel="apple-touch-icon" href="/icons/icon-192.svg" />
```

Adicionar no final do `<body>`:
```html
<script src="/js/pwa.js"></script>
```

### Prompt de instalação — `InstallPromptHandler.razor`

Criar componente `src/Triad.Io.Web/Components/Shared/InstallPromptHandler.razor` incluído em `MainLayout.razor`:

```razor
@inject ISnackbar Snackbar
@inject IJSRuntime JS
@implements IDisposable

@code {
    private bool _shown = false;

    [JSInvokable]
    public static async Task OnInstallPromptAvailable()
    {
        // via DotNetObjectReference ou static — exibir snackbar
    }
}
```

Ao receber o evento `beforeinstallprompt`:
- Exibir `MudSnackbar` com mensagem "Instalar Triad.IO no seu dispositivo" e botão "Instalar"
- Ao clicar em "Instalar": chamar `window.triggerInstallPrompt()` via `IJSRuntime`
- Exibir apenas uma vez por sessão (`_shown` flag)

## Critérios de aceite

- [ ] `manifest.json` criado em `wwwroot/` com todos os campos especificados
- [ ] Ícones SVG placeholder criados em `wwwroot/icons/` (192 e 512)
- [ ] `sw.js` criado em `wwwroot/` com cache de shell assets e fallback offline
- [ ] `offline.html` criado em `wwwroot/` e acessível
- [ ] Service worker registrado via `pwa.js` referenciado em `App.razor`
- [ ] `<link rel="manifest">` e `<meta name="theme-color">` adicionados ao `<head>` de `App.razor`
- [ ] Meta tags iOS (`apple-mobile-web-app-*`) adicionadas
- [ ] `beforeinstallprompt` capturado e dispara `MudSnackbar` com botão "Instalar"
- [ ] Clique em "Instalar" chama `window.triggerInstallPrompt()`
- [ ] Prompt exibido no máximo uma vez por sessão
- [ ] App passa no Lighthouse PWA check (installable + offline fallback)

## Dependências

- `App.razor` em `src/Triad.Io.Web/Components/App.razor` (já existe)
- `MainLayout.razor` em `src/Triad.Io.Web/Components/Layout/MainLayout.razor` (já existe)
- MudBlazor `ISnackbar` já registrado no DI
