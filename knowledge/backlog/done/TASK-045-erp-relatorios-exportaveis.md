---
id: TASK-045
title: ERP — Relatórios de pedidos e produtos exportáveis (CSV)
status: done
agent: backend-dev
priority: medium
phase: 7
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Exportar dados do ERP em CSV: lista de pedidos de venda e movimentações de estoque.
Disponível para planos Pro e Enterprise. Usa streaming via CsvHelper (já instalado em TASK-035).

## Backend

### Endpoints (adicionar ao ErpController)

```
GET /api/erp/orders/export?format=csv       → CSV stream / 403
GET /api/erp/stock/movements/export?format=csv → CSV stream / 403
```

Ambos protegidos com `[RequiresPlan("pro")]` e `[EnableRateLimiting("export")]`.

### Colunas — orders export

| Coluna | Campo |
|--------|-------|
| OrderNumber | OrderNumber |
| Status | Status.ToString() |
| ContactId | ContactId |
| Total | Total |
| Currency | Currency |
| CreatedAt | CreatedAtUtc ISO 8601 |
| ConfirmedAt | ConfirmedAt ISO 8601 |
| DeliveredAt | DeliveredAt ISO 8601 |

### Colunas — stock movements export

| Coluna | Campo |
|--------|-------|
| ProductName | ProductName (desnorm.) |
| SKU | SKU |
| MovementType | Type.ToString() |
| Quantity | Quantity |
| Reason | Reason |
| CreatedAt | CreatedAtUtc ISO 8601 |

### Implementação

Criar métodos em `ErpExportService` (novo) ou adicionar a `SalesOrderService`/`StockService`:
- `ExportOrdersCsvAsync(tenantContext, Stream outputStream)`
- `ExportStockMovementsCsvAsync(tenantContext, Stream outputStream)`

Streaming com cursor MongoDB + `await foreach`.

## Frontend

Adicionar botões de download em `OrdersPage.razor` e `ProductsPage.razor`:

```razor
<MudIconButton Icon="@Icons.Material.Filled.Download"
               Href="/api/erp/orders/export?format=csv"
               download="orders.csv" />
```

## Critérios de aceite

- [ ] `GET /api/erp/orders/export?format=csv` retorna CSV correto
- [ ] `GET /api/erp/stock/movements/export?format=csv` retorna CSV correto
- [ ] Headers Content-Type e Content-Disposition corretos
- [ ] [RequiresPlan("pro")] bloqueia Basic com 403
- [ ] Streaming — sem carregar toda coleção em memória
- [ ] Botões de download em OrdersPage.razor e ProductsPage.razor
- [ ] [EnableRateLimiting("export")] aplicado (depende de TASK-043)

## Dependências

- TASK-037 (SalesOrder e StockMovement devem existir)
- TASK-035 (CsvHelper já instalado)
- TASK-043 (rate limiting export policy)
