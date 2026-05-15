---
id: TASK-032
title: Dashboard home — widgets dinâmicos
status: done
agent: frontend-dev
priority: medium
phase: 3
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Substituir o layout estático de 3 cards da `DashboardHome.razor` por widgets alimentados por dados reais da API, com skeletons durante o carregamento e quick actions de navegação rápida.

## Backend

### `AccountDashboardService` (`src/Triad.Io.Api/Services/AccountDashboardService.cs`)

```csharp
public class DashboardSummaryDto
{
    public int AiMessagesThisMonth { get; set; }
    public int AiMessagesLimit { get; set; }       // int.MaxValue para Pro/Enterprise
    public int CrmContactsCount { get; set; }
    public string ActivePlanName { get; set; }     // "Basic" | "Pro" | "Enterprise"
    public DateTime? PlanExpiresAt { get; set; }
    public bool IsExpired { get; set; }
}
```

Implementar `GetSummaryAsync(TenantContext ctx)`:
1. Contar mensagens de AI do mês atual em `chat_histories` (filtro: AccountId + TenantPrefix + CreatedAtUtc >= primeiro dia do mês)
2. Obter limite de mensagens do `PlanLimitService`
3. Contar documentos em `crm_contacts` para o tenant
4. Buscar plano ativo e data de expiração de `account_plan_subscriptions`

### Endpoint

**GET /api/account/dashboard/summary** (requer autenticação)

Criar em um novo `AccountController` (`src/Triad.Io.Api/Controllers/AccountController.cs`):
- Retorna `DashboardSummaryDto` com status 200
- Nunca retorna 500 — em caso de erro parcial, retornar dados disponíveis com defaults zerados

Registrar `AccountDashboardService` no DI em `Program.cs`.

## Frontend

### `DashboardHome.razor` — atualizar

Arquivo: `src/Triad.Io.Web/Components/Pages/DashboardHome.razor`
Rota: `@page "/dashboard"`

### Estado de loading com `MudSkeleton`

Durante `OnInitializedAsync`, enquanto a chamada à API não retornar, exibir skeletons no lugar dos cards:

```razor
@if (_loading)
{
    <MudSkeleton SkeletonType="SkeletonType.Rectangle" Height="120px" Class="mb-4" />
    <MudSkeleton SkeletonType="SkeletonType.Rectangle" Height="120px" Class="mb-4" />
    <MudSkeleton SkeletonType="SkeletonType.Rectangle" Height="120px" Class="mb-4" />
}
else
{
    <!-- cards reais -->
}
```

### Card 1 — AI Usage

- Título: "Uso de IA este mês"
- Contador: `{aiMessagesThisMonth} / {aiMessagesLimit}` (exibir "Ilimitado" se limit = int.MaxValue)
- `MudProgressLinear` com valor percentual (0% se ilimitado)
- Se `aiMessagesThisMonth >= aiMessagesLimit * 0.9`: exibir aviso em laranja

### Card 2 — CRM

- Título: "Contatos no CRM"
- Valor: `{crmContactsCount}` contatos
- Link rápido: MudButton "Ver todos" navegando para `/dashboard/crm`

### Card 3 — Plano ativo

- Título: "Seu plano"
- Nome do plano em destaque (MudText com Typography="h5")
- Data de expiração formatada (ou "Sem data de expiração" para Enterprise)
- Se `isExpired` ou plano = Basic: botão "Fazer upgrade" → `/dashboard/subscription`

### Quick Actions

Abaixo dos 3 cards, adicionar uma linha de ações rápidas com `MudButton` chips:

```razor
<MudStack Row="true" Spacing="2" Class="mt-4">
    <MudButton StartIcon="@Icons.Material.Filled.PersonAdd"
               Variant="Variant.Outlined"
               OnClick="@(() => Nav.NavigateTo("/dashboard/crm"))">
        Novo Contato
    </MudButton>
    <MudButton StartIcon="@Icons.Material.Filled.Chat"
               Variant="Variant.Outlined"
               OnClick="@(() => Nav.NavigateTo("/dashboard/chat"))">
        Abrir Chat
    </MudButton>
    <MudButton StartIcon="@Icons.Material.Filled.CreditCard"
               Variant="Variant.Outlined"
               OnClick="@(() => Nav.NavigateTo("/dashboard/subscription"))">
        Ver Planos
    </MudButton>
</MudStack>
```

### Chamada à API

Usar `ApiGateway` (ou `HttpClient`) para chamar `/api/account/dashboard/summary`:

```csharp
protected override async Task OnInitializedAsync()
{
    _loading = true;
    _summary = await ApiGateway.GetDashboardSummaryAsync();
    _loading = false;
}
```

Adicionar método `GetDashboardSummaryAsync()` ao `ApiGateway` em `src/Triad.Io.Web/Services/ApiGateway.cs`.

## Critérios de aceite

- [ ] `AccountDashboardService` implementado e registrado no DI
- [ ] `GET /api/account/dashboard/summary` retorna `DashboardSummaryDto` corretamente
- [ ] `DashboardHome.razor` exibe `MudSkeleton` enquanto carrega
- [ ] Card 1 exibe contagem de mensagens AI com barra de progresso
- [ ] Card 2 exibe contagem de contatos CRM com link para a lista
- [ ] Card 3 exibe plano ativo, expiração e botão de upgrade quando aplicável
- [ ] Row de quick actions navega corretamente para as 3 rotas
- [ ] Nenhum dado hardcoded — todos os valores vêm da API
- [ ] Erro na API não quebra a página (fallback com defaults)

## Dependências

- TASK-021 (crm_contacts deve existir para contagem)
- TASK-025 (`PlanLimitService` para limite de AI messages)
- `ApiGateway` em `src/Triad.Io.Web/Services/ApiGateway.cs` deve existir
