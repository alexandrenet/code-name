---
id: TASK-041
title: Multi-tenancy — White-label e domínio personalizado
status: done
agent: fullstack
priority: high
phase: 6
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Permitir que tenants Enterprise personalizem a identidade visual da plataforma com seu próprio nome de marca, logotipo, cores e domínio personalizado. O sistema aplica o tema customizado dinamicamente no carregamento da aplicação Blazor.

## Backend

### Campos na entidade `Account`

Adicionar ao modelo de conta em `src/Triad.Io.Domain/`:

```
CustomDomain     string?   ← ex: "crm.minhaempresa.com"
BrandName        string?
LogoUrl          string?
PrimaryColor     string?   ← hex, ex: "#3A7BD5"
SecondaryColor   string?   ← hex
```

### Endpoints

**`PUT /api/account/branding`** (Admin only):
- Atualiza os campos de marca do tenant autenticado
- Protegido com `[Authorize(Roles = "Admin")]` e `[RequiresPlan("enterprise")]`
- Retorna 200 OK com o objeto de branding atualizado
- Retorna 403 para planos Basic/Pro

**`GET /api/account/branding`**:
- Retorna a configuração de marca do tenant (pelo `Host` header ou por JWT quando autenticado)
- Público — sem `[Authorize]`, pois é necessário antes do login para estilizar a página de login
- Retorna 200 OK `{ brandName, logoUrl, primaryColor, secondaryColor }` ou objeto vazio `{}` se não configurado

### Domain routing — middleware de tenant por domínio

Criar `CustomDomainTenantMiddleware` em `src/Triad.Io.Api/Infrastructure/Middleware/`:

1. Ler header `Host` da requisição
2. Consultar `Account` onde `CustomDomain == host` (cache em memória por 5 minutos — `IMemoryCache`)
3. Se encontrado: injetar `TenantContext` com `AccountId` e `TenantPrefix` do account
4. Se não encontrado: fallback para resolução padrão por JWT
5. Dev: mapear `localhost:5001` para o tenant padrão (`TRIAD` ou conforme `appsettings.Development.json`)

Registrar no pipeline em `Program.cs` antes do `UseAuthentication`.

### Regra de plano

`[RequiresPlan("enterprise")]` no `PUT /api/account/branding`. `GET /api/account/branding` é público e sem gate.

## Frontend

### Página `BrandingPage.razor`

`src/Triad.Io.Web/Components/Pages/BrandingPage.razor` com `@page "/dashboard/branding"`:

**Injeções:**
```razor
@inject AppAuthState Auth
@inject ApiGateway Api
@inject ISnackbar Snackbar
```

**Layout:**
- Título "Marca e Identidade Visual"
- Campos: BrandName (`MudTextField`), LogoUrl (`MudTextField`), CustomDomain (`MudTextField`)
- `MudColorPicker` para PrimaryColor e SecondaryColor
- Seção "Preview" — exibe um mock do NavMenu e AppBar com as cores selecionadas usando um `MudThemeProvider` local com tema temporário
- Botão "Salvar alterações" chamando `PUT /api/account/branding`
- `MudAlert` de aviso: "Após salvar, as mudanças serão aplicadas para todos os usuários do tenant."

### Aplicação dinâmica do tema

Em `src/Triad.Io.Web/Components/App.razor` (ou `MainLayout.razor`), no `OnInitializedAsync`:

1. Chamar `GET /api/account/branding` (sem token, via `HttpClient` direto — é público)
2. Se `primaryColor` ou `secondaryColor` não nulo: construir novo `MudTheme` sobrescrevendo as paletas do `TriadTheme` padrão
3. Passar o tema resultante ao `MudThemeProvider` global

```csharp
var branding = await _httpClient.GetFromJsonAsync<BrandingResponse>("/api/account/branding");
if (branding?.PrimaryColor != null)
{
    _theme = ThemeBuilder.BuildFromBranding(branding, TriadTheme.Default);
}
```

### NavMenu

Em `NavMenu.razor`, adicionar link "Marca" abaixo de "Segurança":

```razor
@if (Auth.CurrentUser?.Plan == "enterprise")
{
    <MudNavLink Href="/dashboard/branding"
                Icon="@Icons.Material.Filled.Palette">Marca</MudNavLink>
}
else
{
    <MudNavLink Disabled="true"
                Icon="@Icons.Material.Filled.Palette">
        Marca
        <MudChip T="string" Size="Size.Small" Color="Color.Default"
                 Class="ml-2">Enterprise</MudChip>
    </MudNavLink>
}
```

## Critérios de aceite

- [ ] 5 campos adicionados à entidade `Account` (CustomDomain, BrandName, LogoUrl, PrimaryColor, SecondaryColor)
- [ ] `PUT /api/account/branding` protegido por Admin + `[RequiresPlan("enterprise")]`
- [ ] `GET /api/account/branding` público, sem auth
- [ ] `CustomDomainTenantMiddleware` resolve tenant por `Host` header com cache de 5 min
- [ ] Dev: `localhost:5001` mapeia para tenant padrão
- [ ] `BrandingPage.razor` com MudColorPicker e seção de preview
- [ ] Tema customizado aplicado globalmente no `MudThemeProvider` a partir da config de branding
- [ ] NavMenu mostra "Marca" ativo para Enterprise, travado com chip para outros planos

## Dependências

- TASK-025 (`[RequiresPlan]` middleware deve existir)
- `knowledge/conventions/backend.md`, `knowledge/conventions/frontend.md`
