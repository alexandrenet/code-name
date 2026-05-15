---
id: TASK-031
title: Internacionalização da UI Blazor (pt-BR, en, es)
status: done
agent: frontend-dev
priority: medium
phase: 3
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Fazer o seletor de idioma da SettingsPage realmente alterar a cultura ativa do Blazor, usando `Microsoft.AspNetCore.Localization` e `IStringLocalizer<SharedResource>` em todas as páginas com texto ao usuário.

## Contexto

Atualmente o seletor de idioma na SettingsPage persiste a preferência apenas no localStorage — a cultura do Blazor (`CultureInfo.CurrentUICulture`) não muda. Esta task conecta as peças para que a troca de idioma seja efetiva.

## Implementação

### 1. Stub de recurso compartilhado

Verificar se `src/Triad.Io.Web/Resources/SharedResource.cs` existe. Se não:

```csharp
// src/Triad.Io.Web/Resources/SharedResource.cs
namespace Triad.Io.Web.Resources;

public class SharedResource { }
```

### 2. Arquivos de resource

Criar/atualizar em `src/Triad.Io.Web/Resources/`:

- `SharedResource.resx` — inglês (default)
- `SharedResource.pt-BR.resx` — português brasileiro
- `SharedResource.es.resx` — espanhol

Chaves a incluir (mínimo obrigatório):

| Key | en | pt-BR | es |
|---|---|---|---|
| Nav.Dashboard | Dashboard | Painel | Panel |
| Nav.Chat | Chat | Chat | Chat |
| Nav.Crm | CRM | CRM | CRM |
| Nav.Pipeline | Pipeline | Pipeline | Pipeline |
| Nav.Team | Team | Equipe | Equipo |
| Nav.Settings | Settings | Configurações | Configuración |
| Nav.Security | Security | Segurança | Seguridad |
| Nav.Subscription | Subscription | Assinatura | Suscripción |
| Btn.Save | Save | Salvar | Guardar |
| Btn.Cancel | Cancel | Cancelar | Cancelar |
| Btn.Invite | Invite | Convidar | Invitar |
| Btn.NewContact | New Contact | Novo Contato | Nuevo Contacto |
| Lbl.Email | Email | Email | Email |
| Lbl.Name | Name | Nome | Nombre |
| Lbl.Role | Role | Papel | Rol |
| Msg.Saved | Saved successfully | Salvo com sucesso | Guardado correctamente |
| Msg.Error | An error occurred | Ocorreu um erro | Ocurrió un error |
| Page.Settings.Title | Settings | Configurações | Configuración |
| Page.Dashboard.Title | Dashboard | Painel | Panel |
| Plan.Basic | Basic | Básico | Básico |
| Plan.Pro | Pro | Pro | Pro |
| Plan.UpgradePrompt | Upgrade to Pro | Faça upgrade para Pro | Actualiza a Pro |

### 3. Registro no Program.cs (Triad.Io.Web)

Verificar se `AddLocalization` e `UseRequestLocalization` já estão configurados. Se não:

```csharp
builder.Services.AddLocalization(opts => opts.ResourcesPath = "Resources");

var supportedCultures = new[] { "en", "pt-BR", "es" };
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("pt-BR")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures));
```

### 4. Aplicar `IStringLocalizer` nas páginas Blazor

Injetar em cada página listada abaixo e substituir strings hardcoded:

```razor
@inject IStringLocalizer<SharedResource> L
```

Páginas a atualizar:
- `DashboardHome.razor` — título, labels dos cards, botões de quick action
- `ChatPage.razor` — placeholder do input, labels
- `SettingsPage.razor` — títulos de seção, labels de campo, botão Salvar
- `SecurityPage.razor` — labels, botões
- `SubscriptionPage.razor` — labels de plano, botões de upgrade

NavMenu: substituir labels de navegação usando `L["Nav.Dashboard"]` etc.

### 5. SettingsPage — aplicar cultura via cookie

Substituir o approach atual (localStorage only) pelo cookie de cultura do ASP.NET:

```razor
@inject NavigationManager Nav

// Ao selecionar idioma:
private void ChangeLanguage(string culture)
{
    Nav.NavigateTo($"/culture?culture={culture}&returnUrl={Uri.EscapeDataString(Nav.Uri)}", forceLoad: true);
}
```

Criar endpoint MVC mínimo em `Triad.Io.Web` (se não existir):

```csharp
// Controllers/CultureController.cs
[Route("[controller]")]
public class CultureController : Controller
{
    [HttpGet]
    public IActionResult Index(string culture, string returnUrl = "/")
    {
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) });
        return LocalRedirect(returnUrl);
    }
}
```

## Critérios de aceite

- [ ] `SharedResource.cs` stub existe
- [ ] 3 arquivos .resx com todas as chaves listadas acima preenchidas
- [ ] `AddLocalization` e `UseRequestLocalization` configurados em `Program.cs`
- [ ] `IStringLocalizer<SharedResource>` injetado e usado em DashboardHome, ChatPage, SettingsPage, SecurityPage, SubscriptionPage
- [ ] NavMenu usa `L[...]` para todos os labels de navegação
- [ ] Trocar idioma na SettingsPage aplica cultura via cookie e recarrega a página com o idioma correto
- [ ] Nenhuma string hardcoded em português nas páginas listadas após a task

## Dependências

- TASK-027 (SettingsPage deve existir)
- Nenhuma dependência de backend novo
