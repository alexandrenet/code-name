---
id: TASK-037
title: ERP — Pedidos de Venda
status: done
agent: fullstack
priority: high
phase: 5
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Implementar o módulo de Pedidos de Venda do ERP — CRUD completo com ciclo de vida (Draft → Confirmed → Shipped → Delivered / Cancelled), integração com estoque via `StockService` e UI em MudBlazor com gerenciamento de itens de linha.

## Backend

### Entidades de domínio (`src/Triad.Io.Domain/Erp/`)

**SalesOrder**:
```
Id                  string (GUID)
AccountId           string
TenantPrefix        string
OrderNumber         string          ← auto-gerado: "ORD-{year}-{seq}"
ContactId           string?
CompanyId           string?
Status              enum: Draft | Confirmed | Shipped | Delivered | Cancelled
Items               List<SalesOrderItem>
Total               decimal         ← computado: soma de Item.Total
Currency            string
Notes               string?
CreatedAtUtc        DateTime
UpdatedAtUtc        DateTime
ConfirmedAt         DateTime?
ShippedAt           DateTime?
DeliveredAt         DateTime?
```

**SalesOrderItem**:
```
ProductId           string
ProductName         string          ← desnormalizado no momento da criação
SKU                 string          ← desnormalizado no momento da criação
Quantity            int
UnitPrice           decimal
Total               decimal         ← computado: Quantity * UnitPrice
```

### Serviço `SalesOrderService` (`src/Triad.Io.Api/Services/SalesOrderService.cs`)

Métodos:
- `CreateAsync(tenantContext, request) → SalesOrder` — cria em status Draft; gera OrderNumber sequencial por tenant/ano
- `UpdateAsync(tenantContext, id, request) → SalesOrder?` — somente em status Draft
- `ConfirmAsync(tenantContext, id) → Result<SalesOrder>` — valida disponibilidade de estoque para cada item via `StockService`; se algum item estiver abaixo da quantidade necessária, retorna lista de erros sem confirmar; em caso de sucesso, chama `StockService.MoveStockAsync` com `Type.Out` para cada item e define `ConfirmedAt`
- `ShipAsync(tenantContext, id) → SalesOrder?` — transição Confirmed → Shipped; define `ShippedAt`
- `DeliverAsync(tenantContext, id) → SalesOrder?` — transição Shipped → Delivered; define `DeliveredAt`
- `CancelAsync(tenantContext, id) → SalesOrder?` — de Draft ou Confirmed; se Confirmed, estorna estoque com `Type.In` por item
- `GetByIdAsync(tenantContext, id) → SalesOrder?`
- `ListAsync(tenantContext, page, pageSize, status?) → PagedResult<SalesOrder>`

### Transições de estado válidas

```
Draft      → Confirmed | Cancelled
Confirmed  → Shipped   | Cancelled
Shipped    → Delivered
Delivered  → (terminal)
Cancelled  → (terminal)
```

Retornar 400 com mensagem descritiva para transições inválidas.

### Endpoints em `ErpController` (`/api/erp`)

```
POST   /api/erp/orders                    → 201 Created
GET    /api/erp/orders                    → 200 OK (paginado, filtro status?)
GET    /api/erp/orders/{id}               → 200 OK / 404
PUT    /api/erp/orders/{id}               → 200 OK / 404 (somente Draft)
POST   /api/erp/orders/{id}/confirm       → 200 OK / 400 (erros de estoque) / 404
POST   /api/erp/orders/{id}/ship          → 200 OK / 400 / 404
POST   /api/erp/orders/{id}/deliver       → 200 OK / 400 / 404
POST   /api/erp/orders/{id}/cancel        → 200 OK / 400 / 404
DELETE /api/erp/orders/{id}               → 204 / 404 (somente Draft)
```

Todos requerem `[Authorize]` e filtro de tenant. Total: 9 endpoints adicionados ao `ErpController`.

### MongoDB

Coleção: `sales_orders`

Indexes a criar no `MongoIndexInitializer`:
1. `(AccountId ASC, TenantPrefix ASC)` — base tenant
2. `(AccountId ASC, TenantPrefix ASC, Status ASC)` — filtro por status
3. `(AccountId ASC, TenantPrefix ASC, ContactId ASC)` — pedidos por contato

Adicionar `IMongoCollection<SalesOrder> SalesOrders` ao `MongoContext`.

## Frontend

### `OrdersPage.razor`

Arquivo: `src/Triad.Io.Web/Components/Pages/Erp/OrdersPage.razor`
Rota: `@page "/dashboard/erp/orders"`

**Layout:**
- Header com título "Pedidos de Venda" e botão "Novo Pedido" (direita)
- `MudDataGrid` com colunas: OrderNumber, Company (nome desnormalizado ou lookup), Status (MudChip), Total (formatado com Currency), CreatedAt, Ações

**Status chips:**
- Draft = `Color.Default`
- Confirmed = `Color.Info`
- Shipped = `Color.Warning`
- Delivered = `Color.Success`
- Cancelled = `Color.Error`

**Coluna Ações:**
- Botão "Editar" (somente Draft)
- Menu de transição de estado respeitando transições válidas:
  - Draft: "Confirmar", "Cancelar"
  - Confirmed: "Marcar como Enviado", "Cancelar"
  - Shipped: "Marcar como Entregue"
- Botão "Ver detalhes"

### `MudDialog` — Criar/Editar Pedido

Campos do formulário:
- ContactId (MudSelect carregado de `/api/crm/contacts`, opcional)
- CompanyId (MudSelect carregado de `/api/crm/companies`, opcional)
- Currency (MudSelect: BRL, USD, EUR)
- Notes (MudTextField multiline, opcional)
- Itens de linha: `MudTable` dentro do dialog com colunas Produto, SKU, Qtd, Preço Unitário, Total, Remover
  - Botão "Adicionar item" abre linha editável: MudSelect de produto (carregado de `/api/erp/products`), ao selecionar preenche SKU e UnitPrice automaticamente
  - Quantidade (MudNumericField, mínimo 1)
  - Total da linha calculado em tempo real
- Rodapé do dialog: Total geral calculado em tempo real
- Botões: Cancelar e Salvar

### Feedback de erro de estoque (Confirm)

Se `POST /api/erp/orders/{id}/confirm` retornar 400 com lista de erros, exibir `MudAlert Severity.Error` com cada item insuficiente: "Produto X: necessário 5, disponível 2".

### NavMenu

Adicionar sub-link "Pedidos" no `MudNavGroup` de ERP:
```razor
<MudNavLink Href="/dashboard/erp/orders" Icon="@Icons.Material.Filled.ShoppingCart">Pedidos</MudNavLink>
```

## Critérios de aceite

- [x] Entidades `SalesOrder` e `SalesOrderItem` criadas em `Triad.Io.Domain/Erp/`
- [x] `SalesOrderService` implementado com todos os métodos
- [x] `OrderNumber` gerado automaticamente no formato "ORD-{year}-{seq}" por tenant
- [x] `ConfirmAsync` valida estoque e retorna erros descritivos por item insuficiente
- [x] `ConfirmAsync` chama `StockService.MoveStockAsync` (Out) para cada item em caso de sucesso
- [x] `CancelAsync` estorna estoque (In) quando o pedido estava Confirmed
- [x] Transições de estado inválidas retornam 400 com mensagem descritiva
- [x] 9 endpoints funcionando com autenticação e filtro de tenant
- [x] 3 indexes criados para `sales_orders`
- [x] `MongoContext` atualizado com `SalesOrders` collection
- [x] `OrdersPage.razor` exibe MudDataGrid com todas as colunas
- [x] Status chips com cores corretas por estado
- [x] Botões de transição de estado respeitam transições válidas
- [x] Dialog de criação/edição com itens de linha dinâmicos (add/remove)
- [x] Total geral calculado em tempo real no dialog
- [x] Erro de estoque insuficiente exibido com detalhes por produto
- [x] Sub-link "Pedidos" adicionado ao MudNavGroup ERP

## Dependências

- TASK-033 (`StockService`, `ErpController`, `Product` já existem)
- TASK-021 (CRM contacts/companies para lookups)
- TASK-026 (padrão de MongoIndexInitializer)
