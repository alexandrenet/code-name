---
id: TASK-028
title: CRM — Pipeline Kanban de Deals
status: done
agent: fullstack
priority: high
phase: 3
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Implementar o módulo de Pipeline de Deals do CRM — board Kanban com deals agrupados por estágio, CRUD completo, feature gateada ao plano Pro.

## Backend

### Entidade `CrmDeal` (`src/Triad.Io.Domain/Crm/CrmDeal.cs`)

```
Id                  string (GUID)
AccountId           string
TenantPrefix        string
Title               string
Value               decimal
Currency            string
ContactId           string?
CompanyId           string?
Stage               enum: Lead | Qualified | Proposal | Negotiation | Won | Lost
ProbabilityPercent  int (0-100)
ExpectedCloseDate   DateTime?
AssignedToUserId    string?
Notes               string?
CreatedAtUtc        DateTime
UpdatedAtUtc        DateTime
```

### Serviço `CrmDealService` (`src/Triad.Io.Api/Services/CrmDealService.cs`)

Métodos:
- `CreateAsync(tenantContext, request) → CrmDeal`
- `UpdateAsync(tenantContext, id, request) → CrmDeal?`
- `MoveStageAsync(tenantContext, id, newStage) → CrmDeal?`
- `DeleteAsync(tenantContext, id) → bool`
- `ListByStageAsync(tenantContext) → Dictionary<Stage, List<CrmDeal>>`

### Endpoints em `CrmController`

```
POST   /api/crm/deals              → 201 Created
GET    /api/crm/deals              → 200 OK (grouped by stage)
PUT    /api/crm/deals/{id}         → 200 OK / 404
PUT    /api/crm/deals/{id}/stage   → 200 OK / 404
DELETE /api/crm/deals/{id}         → 204 No Content / 404
```

Todos requerem `[Authorize]` + `[RequiresPlan("pro")]`. Retornam 403 para plano Basic.

### MongoDB

Coleção: `crm_deals`

Indexes a criar no `MongoIndexInitializer`:
1. `(AccountId ASC, TenantPrefix ASC)` — base tenant
2. `(AccountId ASC, TenantPrefix ASC, Stage ASC)` — grouping por estágio
3. `(AccountId ASC, TenantPrefix ASC, ContactId ASC)` — deals por contato

Adicionar `IMongoCollection<CrmDeal> CrmDeals` ao `MongoContext`.

## Frontend

### `PipelinePage.razor`

Arquivo: `src/Triad.Io.Web/Components/Pages/Crm/PipelinePage.razor`
Rota: `@page "/dashboard/crm/pipeline"`

Layout:
- Verificar plano ao carregar — se Basic, exibir `MudAlert` de upgrade e não carregar o board
- Board: `MudPaper` por estágio em layout horizontal scrollable (flexbox/grid)
- Estágios: Lead, Qualified, Proposal, Negotiation, Won, Lost
- Cada deal: `MudCard` com campos — Title, Value (formatado com Currency), nome da empresa, badge de probabilidade (MudChip colorido por percentual)
- Botão "Move to..." em cada card abre `MudMenu` com os outros estágios
- Botão "Novo Deal" (MudFab ou MudButton no topo da página) abre `MudDialog`

### `MudDialog` — Novo/Editar Deal

Campos do formulário:
- Title (MudTextField, required)
- Value + Currency (MudTextField numérico + MudSelect de moeda)
- Stage (MudSelect)
- ProbabilityPercent (MudSlider 0-100)
- ContactId (MudSelect carregado de /api/crm/contacts)
- CompanyId (MudSelect carregado de /api/crm/companies)
- ExpectedCloseDate (MudDatePicker)
- Notes (MudTextField multiline)

### NavMenu

Adicionar link "Pipeline" dentro do `MudNavGroup` de CRM (abaixo de Contacts):
```razor
<MudNavLink Href="/dashboard/crm/pipeline" Icon="@Icons.Material.Filled.ViewKanban">Pipeline</MudNavLink>
```

### Prompt de upgrade (Basic)

```razor
<MudAlert Severity="Severity.Warning" Class="mb-4">
    O Pipeline de Deals está disponível apenas no plano Pro.
    <MudButton Href="/dashboard/subscription">Fazer upgrade</MudButton>
</MudAlert>
```

## Critérios de aceite

- [ ] Entidade `CrmDeal` criada em `Triad.Io.Domain`
- [ ] `CrmDealService` implementado com todos os métodos
- [ ] 5 endpoints funcionando com autenticação e filtro de tenant
- [ ] Todos os endpoints retornam 403 para plano Basic
- [ ] 3 indexes criados para `crm_deals`
- [ ] `PipelinePage.razor` exibe board Kanban com colunas por estágio
- [ ] Cards mostram título, valor, empresa e probabilidade
- [ ] "Move to..." funciona via MudMenu e chama PUT /stage
- [ ] Dialog de criação/edição funciona com todos os campos
- [ ] Plano Basic vê MudAlert de upgrade em vez do board
- [ ] Link "Pipeline" visível na NavMenu sob CRM

## Dependências

- TASK-021 (CrmController, Contact, Company já existem)
- TASK-025 (RequiresPlan attribute já existe)
- TASK-026 (MongoContext e MongoIndexInitializer já têm padrão)
