---
id: TASK-033
title: ERP — Gestão de Produtos e Estoque
status: done
agent: fullstack
priority: high
phase: 4
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Implementar o módulo ERP de gestão de produtos e controle de estoque. Permite cadastrar produtos com SKU único por tenant, registrar movimentações de entrada/saída/ajuste e consultar histórico. Plano Basic suporta até 200 produtos; plano Pro/Enterprise sem limite.

## Backend

### Entidades de domínio (`src/Triad.Io.Domain/Erp/`)

**Product** (tenant-scoped):
```
Id              string (GUID)
AccountId       string
TenantPrefix    string
Name            string
Description     string?
SKU             string          ← único por tenant
Category        string?
UnitPrice       decimal
Currency        string          ← ex: "BRL", "USD"
StockQuantity   int
MinStockAlert   int             ← 0 = sem alerta
IsActive        bool
CreatedAtUtc    DateTime
UpdatedAtUtc    DateTime
```

**StockMovement** (tenant-scoped):
```
Id              string (GUID)
AccountId       string
TenantPrefix    string
ProductId       string
Type            enum: In | Out | Adjustment
Quantity        int
Reason          string?
ReferenceId     string?         ← ex: ID de pedido externo
CreatedAtUtc    DateTime
CreatedByUserId string
```

### Serviços

**ProductService**:
- `CreateAsync(request, tenantContext)`
- `UpdateAsync(id, request, tenantContext)`
- `DeleteAsync(id, tenantContext)` — soft delete: `IsActive = false`
- `GetByIdAsync(id, tenantContext)`
- `ListAsync(tenantContext, page, pageSize, search, category)`

**StockService**:
- `MoveStockAsync(productId, type, qty, reason, referenceId, tenantContext)`
- `GetMovementsAsync(productId, tenantContext, page, pageSize)`

### Controller

`ErpController` em `/api/erp` com `[Authorize]`:

```
POST   /api/erp/products                           → 201 Created
GET    /api/erp/products                           → 200 OK (paginado, search, category)
GET    /api/erp/products/{id}                      → 200 OK / 404
PUT    /api/erp/products/{id}                      → 200 OK / 404
DELETE /api/erp/products/{id}                      → 204 / 404 (soft delete)
POST   /api/erp/products/{id}/stock/move           → 200 OK (MoveStockAsync)
GET    /api/erp/products/{id}/stock/movements      → 200 OK (paginado)
```

### MongoDB

Coleção `erp_products`:
- Index: `(AccountId, TenantPrefix)`
- Index único: `(AccountId, TenantPrefix, SKU)`
- Index: `(AccountId, TenantPrefix, Category)`

Coleção `erp_stock_movements`:
- Index: `(AccountId, TenantPrefix, ProductId)`
- Index: `(AccountId, TenantPrefix, CreatedAtUtc)` DESC

Registrar no `MongoContext` e inicializar indexes no `MongoIndexInitializer`.

### Regra de plano

Plano Basic: até 200 produtos ativos. Retornar 403 com mensagem de upgrade ao tentar criar além do limite. Sem gate para leitura ou movimentações.

## Frontend

### Página principal

`src/Triad.Io.Web/Components/Pages/Erp/ProductsPage.razor` com `@page "/dashboard/erp/products"`.

**Injeções necessárias:**
```razor
@inject AppAuthState Auth
@inject ApiGateway Api
@inject IDialogService DialogService
@inject ISnackbar Snackbar
```

**Layout:**
- Header com título "Produtos" e botão "Novo Produto" (direita)
- `MudTextField` de busca por nome/SKU com debounce 400ms
- `MudDataGrid` com colunas: SKU, Nome, Categoria, Preço Unitário (formatado), Estoque (vermelho se abaixo de `MinStockAlert`), Status (`MudChip` Ativo/Inativo), Ações

**MudChip de status:**
- `Color.Success` para Ativo, `Color.Default` para Inativo

**Estoque crítico:**
- Quando `StockQuantity < MinStockAlert` e `MinStockAlert > 0`, exibir o valor em vermelho (`Color.Error`)

**MudDialog criação/edição:**
- Campos: Nome (obrigatório), SKU (obrigatório), Categoria, Descrição, Preço Unitário, Moeda, Estoque Inicial, MinStockAlert
- Botões: Cancelar e Salvar

**Botão de movimentação de estoque** em cada linha da grid:
- Abre `MudDialog` com campos: Tipo (MudSelect: Entrada / Saída / Ajuste), Quantidade, Motivo
- Chama `POST /api/erp/products/{id}/stock/move` via ApiGateway
- Recarrega a linha após sucesso

### NavMenu

Em `src/Triad.Io.Web/Components/Layout/NavMenu.razor`, substituir o link ERP desabilitado ("Em breve") por um `MudNavGroup`:

```razor
<MudNavGroup Title="ERP" Icon="@Icons.Material.Filled.Inventory" IconColor="Color.Primary" Expanded="false">
    <MudNavLink Href="/dashboard/erp/products"
                Icon="@Icons.Material.Filled.Inventory2">Produtos</MudNavLink>
</MudNavGroup>
```

### ApiGateway — novos métodos

```csharp
Task<List<ProductResponse>> GetProductsAsync(string token, int page = 1, string? search = null, string? category = null);
Task<ProductResponse> CreateProductAsync(string token, CreateProductRequest request);
Task<ProductResponse> UpdateProductAsync(string token, string id, UpdateProductRequest request);
Task<bool> DeleteProductAsync(string token, string id);
Task<bool> MoveStockAsync(string token, string productId, StockMoveRequest request);
Task<List<StockMovementResponse>> GetStockMovementsAsync(string token, string productId, int page = 1);
```

## Critérios de aceite

- [ ] Entidades `Product` e `StockMovement` criadas em `Triad.Io.Domain/Erp/`
- [ ] Coleções `erp_products` e `erp_stock_movements` no `MongoContext` com todos os indexes
- [ ] `ProductService` e `StockService` implementados com todos os métodos
- [ ] 7 endpoints implementados no `ErpController`
- [ ] SKU é único por tenant — retornar 409 Conflict em duplicata
- [ ] Soft delete: `IsActive = false`, produto não aparece na listagem padrão
- [ ] Plano Basic limitado a 200 produtos ativos — retorna 403 além do limite
- [ ] `StockQuantity` atualizado atomicamente em cada `MoveStockAsync`
- [ ] `ProductsPage.razor` com grid funcional, busca e paginação
- [ ] Estoque abaixo de `MinStockAlert` exibido em vermelho na grid
- [ ] Dialog de movimentação de estoque funcional
- [ ] NavMenu atualizado com `MudNavGroup` ERP e sub-link Produtos
- [ ] Todos os endpoints filtram por tenant

## Dependências

- TASK-021 (padrão de CRUD CRM como referência de implementação)
- `knowledge/conventions/backend.md`, `knowledge/conventions/mongodb.md`, `knowledge/conventions/frontend.md`
