---
id: TASK-042
title: Analytics — Funil de conversão CRM
status: done
agent: fullstack
priority: medium
phase: 6
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Oferecer métricas analíticas do CRM para usuários Pro e Enterprise: funil de conversão por estágio do pipeline, crescimento de contatos por mês e indicadores de taxa de ganho. Sem bibliotecas de charting — visualizações baseadas em MudBlazor nativo (MudProgressLinear, MudSimpleTable).

## Backend

### Endpoints

Todos no `CrmController` (ou novo `CrmAnalyticsController`), com `[Authorize]` e `[RequiresPlan("pro")]`.

**`GET /api/crm/analytics/funnel`**

Retorna contagem e valor total de deals por estágio:

```json
{
  "stages": [
    { "stage": "Lead", "count": 12, "totalValue": 45000 },
    { "stage": "Qualified", "count": 8, "totalValue": 32000 },
    { "stage": "Proposal", "count": 5, "totalValue": 28000 },
    { "stage": "Won", "count": 3, "totalValue": 18000 }
  ]
}
```

Agregar via MongoDB aggregation pipeline: `$match` (tenant), `$group` por `Stage`, `$sort` por ordem de pipeline definida no tenant ou alfabética.

**`GET /api/crm/analytics/contacts-growth`**

Retorna novos contatos por mês nos últimos 6 meses:

```json
{
  "months": ["2025-12", "2026-01", "2026-02", "2026-03", "2026-04", "2026-05"],
  "counts": [5, 8, 12, 7, 15, 9]
}
```

Agregar com `$group` por `{ year: { $year: "$CreatedAtUtc" }, month: { $month: "$CreatedAtUtc" } }`, filtrar `CreatedAtUtc >= now - 6 meses`.

**`GET /api/crm/analytics/win-rate`**

```json
{
  "totalDeals": 50,
  "wonDeals": 18,
  "lostDeals": 7,
  "winRate": 36.0,
  "avgDealValue": 2500.00
}
```

`winRate = wonDeals / (wonDeals + lostDeals) * 100`. `avgDealValue` calculado sobre todos os deals do tenant.

### Implementação

Criar `CrmAnalyticsService` em `src/Triad.Io.Api/Services/` com os três métodos de agregação. Usar `IMongoCollection<Deal>.Aggregate()` com pipeline MongoDB para evitar carregamento em memória.

## Frontend

### Página `CrmAnalyticsPage.razor`

`src/Triad.Io.Web/Components/Pages/Crm/CrmAnalyticsPage.razor` com `@page "/dashboard/crm/analytics"`:

**Injeções:**
```razor
@inject AppAuthState Auth
@inject ApiGateway Api
```

**Layout em MudGrid:**

**Card 1 — Funil de conversão** (`MudPaper` com título "Funil de Pipeline"):
- `MudSimpleTable` com colunas: Estágio | Deals | Valor Total | Proporção
- Coluna "Proporção": `MudProgressLinear` com `Value` calculado como `count / maxCount * 100`
- Exibir valor total em moeda (BRL formatado)

**Card 2 — Crescimento de contatos** (`MudPaper` com título "Novos Contatos (6 meses)"):
- `MudSimpleTable` com colunas: Mês | Novos Contatos | Tendência
- Coluna "Tendência": `MudProgressLinear` com `Value` proporcional ao máximo do período
- Formatar mês como "Jan/26", "Fev/26" etc.

**Card 3 — Taxa de ganho** (`MudPaper` com título "Performance de Deals"):
- `MudText Typo="Typo.h2"` exibindo `winRate`% em destaque
- Abaixo: stats em linha — "Ganhos: X | Perdidos: Y | Total: Z"
- `MudText Typo="Typo.body1"` "Ticket médio: R$ {avgDealValue:N2}"

**Estado de upgrade:** se o plano for Basic, exibir `MudAlert` com link para `/dashboard/subscription` em vez dos cards.

### NavMenu

Em `NavMenu.razor`, dentro do `MudNavGroup` de CRM, adicionar:

```razor
<MudNavLink Href="/dashboard/crm/analytics"
            Icon="@Icons.Material.Filled.BarChart">Analytics</MudNavLink>
```

Para plano Basic: exibir o link com `Disabled="true"` e chip "Pro".

### ApiGateway — novos métodos

```csharp
Task<FunnelResponse> GetCrmFunnelAsync(string token);
Task<ContactsGrowthResponse> GetContactsGrowthAsync(string token);
Task<WinRateResponse> GetWinRateAsync(string token);
```

## Critérios de aceite

- [ ] 3 endpoints implementados e filtrados por tenant
- [ ] `[RequiresPlan("pro")]` — Basic recebe 403
- [ ] Aggregation feita no MongoDB (não em memória)
- [ ] `CrmAnalyticsPage.razor` em `/dashboard/crm/analytics`
- [ ] Funil exibe MudProgressLinear proporcional ao estágio com maior count
- [ ] Crescimento exibe 6 meses com mini-barra proporcional
- [ ] Win rate exibe percentual em destaque + stats de suporte + ticket médio
- [ ] Basic vê banner de upgrade em vez dos dados
- [ ] NavMenu com sub-link "Analytics" no grupo CRM (travado para Basic)
- [ ] ApiGateway com 3 novos métodos

## Dependências

- TASK-028 (deals CRM para funil e win rate)
- TASK-021 (contatos para contacts-growth)
- TASK-025 (`[RequiresPlan]` middleware)
- `knowledge/conventions/backend.md`, `knowledge/conventions/frontend.md`
