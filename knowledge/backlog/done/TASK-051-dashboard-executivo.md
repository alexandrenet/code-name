---
id: TASK-051
title: Dashboard executivo consolidado (CEO view)
status: done
agent: fullstack
priority: high
phase: 8
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Criar uma página de dashboard executivo consolidando métricas de CRM e ERP em uma única
visualização de alto nível: receita, deals no pipeline, pedidos pendentes, contatos ativos.

## Backend

### Endpoint `GET /api/dashboard/executive`

Novo controller `ExecutiveDashboardController` (ou adicionar a `AccountController`).
Requer auth. Combina dados de:
- Contacts count (CRM)
- Deals total value por estágio Won (last 30 days)
- SalesOrders revenue (last 30 days, status=Delivered)
- Pending orders count (Draft+Confirmed+Shipped)
- Low stock products count

Retorna `ExecutiveSummaryDto`:
```csharp
public class ExecutiveSummaryDto
{
    public int ActiveContacts { get; set; }
    public decimal WonDealsValue30d { get; set; }
    public decimal OrdersRevenue30d { get; set; }
    public int PendingOrders { get; set; }
    public int LowStockProducts { get; set; }
    public List<MonthlyRevenuePoint> MonthlyRevenue { get; set; }  // últimos 6 meses
}
public record MonthlyRevenuePoint(string Month, decimal Revenue);
```

Usar `Task.WhenAll` para consultas paralelas. Nunca retornar 500.

## Frontend

### `ExecutiveDashboardPage.razor`
`@page "/dashboard/executive"`

**Layout em MudGrid:**
- 5 KPI cards topo: Contatos Ativos, Deals Ganhos (30d), Receita ERP (30d), Pedidos Pendentes, Produtos em Alerta
- Card grande: tabela de receita mensal (MudSimpleTable, 6 meses, MudProgressLinear proporcional)
- Botões de ação rápida: "Ver Pipeline", "Ver Pedidos", "Ver Produtos Críticos"

### NavMenu
Adicionar link "Executivo" no início da navegação principal (antes do CRM group):
```razor
<MudNavLink Href="/dashboard/executive" Icon="@Icons.Material.Filled.Leaderboard">Executivo</MudNavLink>
```

## Critérios de aceite
- [ ] `GET /api/dashboard/executive` retorna todos os campos do DTO
- [ ] Consultas paralelas com Task.WhenAll
- [ ] ExecutiveDashboardPage.razor com 5 KPI cards
- [ ] Tabela de receita mensal com MudProgressLinear
- [ ] Link "Executivo" no NavMenu
- [ ] Nunca retorna 500 (defaults zerados em erro)

## Dependências
- TASK-028 (CrmDeal), TASK-037 (SalesOrder), TASK-033 (ErpProduct)
