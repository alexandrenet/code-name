---
id: TASK-063
title: Internacionalização completa (i18n) — todo o sistema
status: done
agent: frontend-dev
priority: high
phase: 10
created: 2026-05-12
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

**Regra arquitetural:** Todo texto visível ao usuário deve respeitar o idioma selecionado.
Isso inclui labels, títulos, placeholders, toasts, dialogs, chips de status, mensagens de erro
e qualquer string literal em `.razor`. Hardcoded Portuguese é considerado bug.

Migrar TODAS as páginas Blazor existentes para `IStringLocalizer<SharedResource>` com
traduções completas em pt-BR, en-US e es-ES.

## Frontend

### Arquivos de recurso

Atualizar os três arquivos em `src/Triad.Io.Web/Resources/`:
- `SharedResource.resx` — pt-BR (idioma padrão)
- `SharedResource.en.resx` — en-US
- `SharedResource.es.resx` — es-ES

Padrão de chave: `PageName_ElementDescription`, ex: `Calendar_NewActivity`, `Executive_ActiveContacts`.

### Páginas a cobrir (TODAS)

Percorrer todos os arquivos `.razor` em `Components/Pages/` e `Components/Shared/` e para cada um:
1. Injetar `@inject IStringLocalizer<SharedResource> L`
2. Substituir todas as strings literais por `@L["ChaveDaString"]`
3. Adicionar a chave nos três arquivos `.resx` com tradução real (não placeholder)

Páginas prioritárias (mais recentes, menor cobertura):
- `ExecutiveDashboardPage.razor`
- `TeamProductivityPage.razor`
- `Crm/CalendarPage.razor`
- `Crm/ContactsPage.razor` (incluindo dialog de importação)
- `SubscriptionPage.razor`
- `BrandingPage.razor`
- `NavMenu.razor` (todos os labels de navegação)
- `MainLayout.razor` (AppBar texts)

Páginas já com cobertura parcial — revisar e completar:
- `Crm/CrmDashboardPage.razor`
- `Crm/PipelinePage.razor`
- `Erp/*.razor`
- `SettingsPage.razor`

### Toasts e Dialogs

MudSnackbar e MudDialog em todas as páginas devem usar `@L[...]` em vez de strings literais.
Mensagens de sucesso/erro vindas da API que são exibidas na UI devem ser traduzidas no frontend
usando o código de erro como chave, não o texto raw da API.

### Seletor de idioma

Em `MainLayout.razor` (menu de perfil/avatar no AppBar):
- Adicionar submenu "Idioma / Language" com 3 opções: Português, English, Español
- Ao selecionar: `localStorage.setItem('triad_lang', cultura)` via JS interop
- Recarregar: `NavigationManager.NavigateTo(uri, forceLoad: true)`

### Detecção de cultura no startup (`src/Triad.Io.Web/Program.cs`)

```csharp
var supportedCultures = new[] { "pt-BR", "en-US", "es-ES" };
builder.Services.Configure<RequestLocalizationOptions>(opts =>
{
    opts.SetDefaultCulture("pt-BR")
        .AddSupportedCultures(supportedCultures)
        .AddSupportedUICultures(supportedCultures);
    opts.RequestCultureProviders.Insert(0, new CustomCookieCultureProvider());
});
```

Criar `CustomCookieCultureProvider` que lê `triad_lang` do cookie (JS envia cookie no startup).

## Regra para tarefas futuras

Qualquer nova página ou componente criado pelo time deve:
- Incluir `@inject IStringLocalizer<SharedResource> L` desde o início
- Adicionar todas as chaves nos 3 arquivos `.resx`
- Incluir "Strings externalizadas para SharedResource (pt-BR/en-US/es-ES)" nos critérios de aceite

## Critérios de aceite

- [ ] `RequestLocalizationOptions` configurado em Program.cs com 3 culturas
- [ ] Seletor de idioma funcional no AppBar, preferência persiste após reload
- [ ] Nenhuma string hardcoded restante em NENHUMA página `.razor`
- [ ] Todos os toasts e dialogs usando `@L[...]`
- [ ] Traduções completas (não placeholder) em en-US e es-ES para todas as chaves
- [ ] NavMenu e MainLayout totalmente traduzidos

## Dependências

- Todas as páginas das fases anteriores devem existir (TASK-050 a TASK-059)
