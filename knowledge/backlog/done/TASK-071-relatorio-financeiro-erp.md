---
id: TASK-071
title: Relatório financeiro consolidado (ERP)
status: done
agent: fullstack
priority: medium
phase: 11
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Dashboard financeiro do ERP com receita mensal, ticket médio, produtos mais vendidos e evolução de pedidos por status.

## Backend

### Endpoint

**`GET /api/erp/reports/financial?year={year}`**
- `[Authorize]` + `[RequiresPlan("pro")]`
- Agrega SalesOrders do ano informado:
  - **Receita por mês**: SalesOrders com `Status = Delivered`, agrupadas por mês, somando `Total`
  - **Count por status**: total de pedidos agrupados por `Status` (Pending, Confirmed, Delivered, Cancelled)
  - **Ticket médio**: média de `Total` sobre todos os pedidos entregues no ano
  - **Top 5 produtos por receita**: expandir itens dos pedidos entregues, somar `(Quantity * UnitPrice)` por produto, retornar top 5
- Usar `Task.WhenAll` para agregações paralelas via MongoDB aggregation pipeline

### DTO de retorno

```csharp
public class FinancialReportDto
{
    public int Year { get; set; }
    public MonthlyRevenueDto[] MonthlyRevenue { get; set; }  // 12 entradas, Revenue=0 se sem pedidos
    public StatusBreakdownDto StatusBreakdown { get; set; }
    public decimal AverageTicket { get; set; }
    public TopProductDto[] TopProducts { get; set; }  // top 5
}

public class MonthlyRevenueDto
{
    public int Month { get; set; }
    public string MonthName { get; set; }  // "Jan", "Fev", etc.
    public decimal Revenue { get; set; }
}

public class StatusBreakdownDto
{
    public int Pending { get; set; }
    public int Confirmed { get; set; }
    public int Delivered { get; set; }
    public int Cancelled { get; set; }
}

public class TopProductDto
{
    public string ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal TotalRevenue { get; set; }
    public int UnitsSold { get; set; }
}
```

## Frontend

### `ErpFinancialReportPage.razor`
`@page "/dashboard/erp/financial"`

**Layout:**

- **Seletor de ano**: `MudSelect<int>` com últimos 3 anos (ano atual, -1, -2), chama endpoint ao mudar
- **4 KPI cards** (MudCard em MudGrid xs="12" sm="6" md="3"):
  - Receita Total do ano (soma de MonthlyRevenue)
  - Ticket Médio (AverageTicket formatado)
  - Pedidos Entregues (StatusBreakdown.Delivered)
  - Pedidos Cancelados (StatusBreakdown.Cancelled)
- **Tabela de receita mensal**: MudSimpleTable com colunas Mês / Receita / Barra proporcional (`MudProgressLinear` com valor relativo ao mês de maior receita)
- **Tabela top 5 produtos**: MudSimpleTable com colunas Produto / Unidades Vendidas / Receita Total
- **Botão exportar CSV**: chama endpoint existente de export (TASK-045 / TASK-035) passando filtro do ano

### NavMenu

Adicionar link "Financeiro" no grupo ERP do `NavMenu.razor`:
```razor
<MudNavLink Href="/dashboard/erp/financial" Icon="@Icons.Material.Filled.BarChart">
    Financeiro
</MudNavLink>
```

## Critérios de aceite

- [ ] `GET /api/erp/reports/financial?year={year}` retorna todos os campos do DTO
- [ ] `[RequiresPlan("pro")]` ativo — retorna 403 para plano Basic
- [ ] Agregações paralelas via `Task.WhenAll`
- [ ] Página com seletor de ano e 4 KPI cards
- [ ] Tabela mensal com MudProgressLinear proporcional
- [ ] Tabela top 5 produtos
- [ ] Botão exportar CSV funcional
- [ ] Link "Financeiro" no NavMenu ERP

## Dependências

- TASK-037 (SalesOrder), TASK-038 (ErpDashboardService), TASK-025 (RequiresPlan)
- TASK-045 (export CSV endpoint)
