---
id: TASK-038
title: ERP — Dashboard ERP
status: done
agent: fullstack
priority: medium
phase: 5
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Criar o dashboard consolidado do módulo ERP com métricas-chave de produtos, estoque e pedidos, alimentado por endpoint dedicado com agregações MongoDB, e exibido em `ErpDashboardPage.razor` com cards, tabela de top produtos e alerta de estoque crítico.

## Backend

### Serviço `ErpDashboardService` (`src/Triad.Io.Api/Services/ErpDashboardService.cs`)

DTO de resposta:
```csharp
public class ErpDashboardSummaryDto
{
    public int TotalProducts { get; set; }
    public int LowStockCount { get; set; }
    public int TotalOrdersThisMonth { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public int PendingOrdersCount { get; set; }       // Status: Draft + Confirmed + Shipped
    public List<TopSellingProductDto> TopSellingProducts { get; set; }  // top 5 por quantidade vendida
}

public class TopSellingProductDto
{
    public string ProductId { get; set; }
    public string ProductName { get; set; }
    public string SKU { get; set; }
    public int TotalQuantitySold { get; set; }
    public decimal TotalRevenue { get; set; }
}
```

Implementar `GetSummaryAsync(TenantContext ctx)` com consultas paralelas (`Task.WhenAll`):
1. **TotalProducts**: count de `erp_products` com `IsActive = true` para o tenant
2. **LowStockCount**: count de `erp_products` onde `StockQuantity < MinStockAlert` e `MinStockAlert > 0` e `IsActive = true`
3. **TotalOrdersThisMonth**: count de `sales_orders` com `CreatedAtUtc >= primeiro dia do mês` para o tenant
4. **RevenueThisMonth**: `$group` + `$sum` de `Total` em `sales_orders` com status Delivered e `DeliveredAt >= primeiro dia do mês`
5. **PendingOrdersCount**: count de `sales_orders` com status in [Draft, Confirmed, Shipped]
6. **TopSellingProducts**: agregação `$unwind` em `Items`, `$group` por `ProductId` somando `Quantity` e `Total`, `$sort` descending, `$limit 5`

### Endpoint

**GET /api/erp/dashboard/summary** (requer autenticação)

Criar em `ErpController`:
- Retorna `ErpDashboardSummaryDto` com status 200
- Nunca retorna 500 — em erro parcial, retornar campos disponíveis com defaults zerados

Registrar `ErpDashboardService` no DI em `Program.cs`.

## Frontend

### `ErpDashboardPage.razor`

Arquivo: `src/Triad.Io.Web/Components/Pages/Erp/ErpDashboardPage.razor`
Rota: `@page "/dashboard/erp"`

**Cards de métricas (MudGrid 2x2 ou linha de 4):**
1. "Total de Produtos" — valor: `totalProducts`
2. "Abaixo do Mínimo" — valor: `lowStockCount` em `Color.Error` se > 0; label em vermelho
3. "Pedidos este mês" — valor: `totalOrdersThisMonth`
4. "Receita este mês" — valor: `revenueThisMonth` formatado como moeda

**Alerta de estoque crítico:**
```razor
@if (_summary?.LowStockCount > 0)
{
    <MudAlert Severity="Severity.Warning" Class="my-4">
        @_summary.LowStockCount produto(s) abaixo do estoque mínimo.
        <MudButton Href="/dashboard/erp/products?lowStock=true" Variant="Variant.Text">
            Ver produtos críticos
        </MudButton>
    </MudAlert>
}
```

**Tabela top 5 produtos mais vendidos:**
```razor
<MudSimpleTable>
    <thead>
        <tr>
            <th>Produto</th>
            <th>SKU</th>
            <th>Qtd Vendida</th>
            <th>Receita</th>
        </tr>
    </thead>
    <tbody>
        @foreach (var p in _summary.TopSellingProducts)
        {
            <tr>
                <td>@p.ProductName</td>
                <td>@p.SKU</td>
                <td>@p.TotalQuantitySold</td>
                <td>@p.TotalRevenue.ToString("C")</td>
            </tr>
        }
    </tbody>
</MudSimpleTable>
```

**Skeletons durante carregamento:** exibir `MudSkeleton` nos cards e tabela enquanto a API não responde.

### ApiGateway — novo método

```csharp
Task<ErpDashboardSummaryDto?> GetErpDashboardSummaryAsync(string token);
```

### NavMenu

Adicionar "Visão Geral" como primeiro sub-link do `MudNavGroup` ERP:
```razor
<MudNavGroup Title="ERP" Icon="@Icons.Material.Filled.Inventory" IconColor="Color.Primary" Expanded="false">
    <MudNavLink Href="/dashboard/erp" Icon="@Icons.Material.Filled.Dashboard">Visão Geral</MudNavLink>
    <MudNavLink Href="/dashboard/erp/products" Icon="@Icons.Material.Filled.Inventory2">Produtos</MudNavLink>
    <MudNavLink Href="/dashboard/erp/orders" Icon="@Icons.Material.Filled.ShoppingCart">Pedidos</MudNavLink>
</MudNavGroup>
```

## Critérios de aceite

- [x] `ErpDashboardService` implementado com todas as 6 métricas em consultas paralelas
- [x] Agregação top 5 produtos usa `$unwind` + `$group` + `$sort` + `$limit` no MongoDB
- [x] `GET /api/erp/dashboard/summary` retorna `ErpDashboardSummaryDto` completo
- [x] Endpoint nunca retorna 500 (defaults zerados em erro parcial)
- [x] `ErpDashboardPage.razor` exibe 4 cards de métricas corretamente
- [x] Card "Abaixo do Mínimo" exibe valor em vermelho quando > 0
- [x] `MudAlert` de estoque crítico exibido quando `lowStockCount > 0` com link para lista filtrada
- [x] `MudSimpleTable` exibe top 5 produtos vendidos
- [x] Skeletons exibidos durante carregamento
- [x] "Visão Geral" adicionado como primeiro sub-link do MudNavGroup ERP
- [x] `ErpDashboardService` registrado no DI

## Dependências

- TASK-033 (`erp_products`, `StockMovement`, `ErpController` já existem)
- TASK-037 (`sales_orders` deve existir para agregações de pedidos)
