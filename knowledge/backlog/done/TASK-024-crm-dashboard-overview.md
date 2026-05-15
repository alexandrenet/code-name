---
id: TASK-024
title: CRM — Dashboard de visão geral (Blazor + MudBlazor)
status: done
agent: frontend-dev
priority: medium
created: 2026-05-13
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Criar a página principal do módulo CRM — um dashboard com métricas rápidas e lista de contatos recentes. É a primeira tela que o usuário vê ao entrar no CRM (`/dashboard/crm`). Usa somente componentes MudBlazor nativos, sem bibliotecas de gráfico externas nesta fase.

## Contexto técnico

### Arquitetura do frontend

O dashboard usa Blazor Server com MudBlazor 9.4.0. A página é um Razor component em `src/Triad.Io.Web/Components/Pages/Crm/`. O padrão de referência é `src/Triad.Io.Web/Components/Pages/DashboardHome.razor`.

### Arquivo a criar

```
src/Triad.Io.Web/Components/Pages/Crm/CrmDashboardPage.razor   ← @page "/dashboard/crm"
```

### Injeções necessárias

```razor
@inject AppAuthState Auth
@inject ApiGateway Api
@inject NavigationManager Nav
```

### Layout da página

#### Cards de métrica (linha superior)

Usar `MudGrid` com 3 colunas (`xs="12" sm="4"`) contendo `MudCard`:

1. **Total de Contatos**
   - Número grande (`MudText Typo="Typo.h4"`)
   - `MudProgressLinear` visível apenas se o plano for Basic (mostra `contactLimitPercent`)
   - Texto auxiliar: "X de 500 permitidos" (Basic) ou sem texto de limite (Pro/Enterprise)
   - Color do `MudProgressLinear`: `Color.Success` abaixo de 80%, `Color.Warning` entre 80–99%, `Color.Error` em 100%

2. **Total de Empresas**
   - Número grande
   - Ícone `Icons.Material.Filled.Business`

3. **Atividades Recentes**
   - Contagem de atividades criadas nos últimos 7 dias (campo `recentActivityCount` do summary)
   - Ícone `Icons.Material.Filled.Timeline`

#### Contatos recentes (tabela)

`MudSimpleTable` com colunas: Nome, Email, Data de cadastro, Ações:

```razor
<MudSimpleTable Dense="true" Striped="true" Hover="true">
    <thead>
        <tr>
            <th>Nome</th>
            <th>Email</th>
            <th>Cadastrado em</th>
            <th></th>
        </tr>
    </thead>
    <tbody>
        @foreach (var contact in _summary.RecentContacts)
        {
            <tr style="cursor:pointer;" @onclick="@(() => Nav.NavigateTo("/dashboard/crm/contacts"))">
                <td>@contact.Name</td>
                <td>@contact.Email</td>
                <td>@contact.CreatedAtUtc.ToString("dd/MM/yyyy")</td>
                <td>
                    <MudIconButton Icon="@Icons.Material.Filled.OpenInNew" Size="Size.Small"
                                   Href="/dashboard/crm/contacts" />
                </td>
            </tr>
        }
    </tbody>
</MudSimpleTable>
```

Exibir até 5 contatos. Abaixo da tabela, link "Ver todos os contatos →" navegando para `/dashboard/crm/contacts`.

#### Banner de upgrade (condicional)

Visível apenas quando `contactLimitPercent >= 80` e plano Basic:

```razor
@if (_showUpgradeBanner)
{
    <MudAlert Severity="Severity.Warning" ShowCloseIcon="true"
              CloseIconClicked="@(() => _showUpgradeBanner = false)"
              Class="mb-4">
        Você está com @_summary.TotalContacts de 500 contatos permitidos no plano Basic.
        <MudLink Href="/dashboard/subscription">Faça upgrade para Pro</MudLink> para contatos ilimitados.
    </MudAlert>
}
```

### Endpoint de API necessário (backend)

Criar `GET /api/crm/dashboard/summary` no `CrmController` (API). Implementar `CrmDashboardService` em `src/Triad.Io.Api/Services/` com método `GetSummaryAsync(tenantContext)` que faz 3 queries MongoDB em paralelo (contagens de `crm_contacts`, `crm_companies`, `crm_activities` recentes).

Contrato de resposta:
```json
{
  "totalContacts": 123,
  "contactLimit": 500,
  "contactLimitPercent": 24.6,
  "isBasicPlan": true,
  "totalCompanies": 18,
  "recentActivityCount": 7,
  "recentContacts": [
    { "id": "...", "name": "João Silva", "email": "joao@ex.com", "createdAtUtc": "2026-05-10T14:00:00Z" }
  ]
}
```

### ApiGateway — novo método

Adicionar em `src/Triad.Io.Web/Services/ApiGateway.cs`:

```csharp
Task<CrmDashboardSummary> GetCrmDashboardSummaryAsync(string token);
```

### ViewModel local na página (record ou classe)

```csharp
private record CrmDashboardSummary(
    int TotalContacts,
    int ContactLimit,
    double ContactLimitPercent,
    bool IsBasicPlan,
    int TotalCompanies,
    int RecentActivityCount,
    List<RecentContactItem> RecentContacts
);

private record RecentContactItem(string Id, string Name, string? Email, DateTime CreatedAtUtc);
```

### NavMenu

A atualização do NavMenu com `MudNavGroup` CRM (incluindo sub-link para `/dashboard/crm`) é especificada em TASK-023. Esta tarefa apenas consome a rota `/dashboard/crm` — não duplicar a alteração de NavMenu.

## Critérios de aceite

- [ ] `CrmDashboardPage.razor` com `@page "/dashboard/crm"` criada e funcional
- [ ] 3 cards MudCard exibem métricas carregadas da API
- [ ] `MudProgressLinear` no card de contatos aparece apenas para plano Basic
- [ ] Color do `MudProgressLinear` muda conforme o percentual (verde/amarelo/vermelho)
- [ ] `MudSimpleTable` exibe até 5 contatos recentes com link para a listagem completa
- [ ] Clicar em uma linha da tabela navega para `/dashboard/crm/contacts`
- [ ] Banner de upgrade exibido quando `contactLimitPercent >= 80` e `isBasicPlan = true`
- [ ] Banner é dispensável (fechar via `CloseIconClicked`)
- [ ] `ApiGateway.GetCrmDashboardSummaryAsync` implementado e chamado no `OnInitializedAsync`
- [ ] Endpoint `GET /api/crm/dashboard/summary` implementado no backend com `CrmDashboardService`
- [ ] Nenhuma biblioteca de charting externa adicionada ao projeto
- [ ] Página carrega em menos de 500ms (sem N+1 — usar queries agregadas em paralelo no service)

## Contexto

- Depende de: TASK-021 (contatos/empresas), TASK-022 (atividades)
- Padrão de página Blazor: `src/Triad.Io.Web/Components/Pages/DashboardHome.razor`
- NavMenu: ver TASK-023 para a adição do `MudNavGroup` CRM
- Backend: criar `CrmDashboardService` em `src/Triad.Io.Api/Services/`
- Convenções: `knowledge/conventions/backend.md`, `knowledge/conventions/frontend.md`
