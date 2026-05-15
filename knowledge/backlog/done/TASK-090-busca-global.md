---
id: TASK-090
title: Busca global no dashboard
status: done
agent: fullstack
priority: low
phase: 16
created: 2026-05-13
updated: 2026-05-13
---

## Objetivo

Permitir que o usuário faça buscas em tempo real por contatos, empresas, pedidos e produtos diretamente na barra de navegação do dashboard, com navegação rápida para o item encontrado.

## Backend

### `GET /api/search?q={query}&limit=10`

- Autorização: [Authorize] — scoped ao tenant do usuário autenticado
- Busca em paralelo via `Task.WhenAll`:
  - `CrmContacts` — por nome ou email (case-insensitive, text index MongoDB)
  - `CrmCompanies` — por nome
  - `SalesOrders` — por orderNumber
  - `ErpProducts` — por nome ou SKU
- Retorna lista unificada de `SearchResultItem`:
  ```csharp
  record SearchResultItem(string Type, string Id, string Title, string Subtitle, string Url);
  ```
- `Type` values: `"contact"`, `"company"`, `"order"`, `"product"`
- `Url` examples: `/dashboard/crm/contacts?id=...`, `/dashboard/erp/orders?id=...`
- Máximo `limit` resultados no total (distribuídos entre tipos)
- Retorna lista vazia (não 404) se sem resultados

## Frontend

### GlobalSearch.razor

- Componente standalone adicionado ao AppBar do `MainLayout.razor` (entre título e toggle de dark mode)
- Usar `MudAutocomplete<SearchResultItem>` com debounce de 300ms
- Chamar `GET /api/search?q={value}&limit=10` via `ApiGateway`
- Item do autocomplete exibe: ícone por tipo (Person, Business, ShoppingCart, Inventory), Title em negrito, Subtitle em texto secundário
- Ao selecionar item: `NavigationManager.NavigateTo(item.Url)`
- Estado de carregamento com `MudProgressCircular` dentro do campo

## i18n

| Chave | pt-BR |
|---|---|
| Search_Placeholder | Buscar no dashboard... |
| Search_NoResults | Nenhum resultado encontrado |
| Search_Contacts | Contatos |
| Search_Companies | Empresas |
| Search_Orders | Pedidos |
| Search_Products | Produtos |

## Critérios de aceite

- [x] `GET /api/search` retorna resultados de todos os 4 tipos em paralelo
- [x] `GlobalSearch.razor` exibe no AppBar com debounce de 300ms
- [x] Seleção de item navega para a URL correta
- [x] Ícone diferente por tipo de resultado
- [x] Lista vazia exibe mensagem `Search_NoResults`
- [x] Todas as strings usam IStringLocalizer

## Dependências

- TASK-021 (CRM contacts backend)
- TASK-037 (ERP pedidos de venda)
- TASK-033 (ERP produtos e estoque)

## Delega��o

Delegado pelo @pm para @fullstack em 2026-05-13. Execu��o aut�noma conforme knowledge/conventions/agents.md.
## Entrega

- Busca global adicionada ao AppBar do dashboard.
- Backend consulta contatos, empresas, pedidos e produtos em paralelo.
- Estado vazio validado no browser com `Nenhum resultado encontrado`.
- `dotnet build Triad.Io.sln --no-restore` e `dotnet test Triad.Io.sln --no-restore` executados com sucesso.
- Docker web reconstruido e validado em `http://localhost:5300/dashboard`.