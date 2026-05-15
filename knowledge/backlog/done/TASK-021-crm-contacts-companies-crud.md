---
id: TASK-021
title: CRM — CRUD de Contatos e Empresas (backend)
status: done
agent: backend-dev
priority: high
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-12
---

## Objetivo

Implementar o backend completo para gestão de contatos (pessoas físicas e jurídicas) e empresas (contas), incluindo entidades de domínio, coleções MongoDB, serviços e endpoints REST. Esta é a fundação do módulo CRM.

## Contexto técnico

### Entidades de domínio (criar em `src/Triad.Io.Domain/Crm/`)

**Contact** (tenant-scoped):
```
Id              string (GUID)
AccountId       string
TenantPrefix    string
Type            enum: Person | Company
Name            string
Email           string?
Phone           string?
CompanyId       string?        ← FK para CrmCompany
Tags            string[]
Notes           string?
CreatedAtUtc    DateTime
UpdatedAtUtc    DateTime?
```

**CrmCompany** (tenant-scoped):
```
Id              string (GUID)
AccountId       string
TenantPrefix    string
Name            string
TaxId           string?        ← CNPJ/VAT
Website         string?
Phone           string?
Email           string?
Tags            string[]
Notes           string?
CreatedAtUtc    DateTime
UpdatedAtUtc    DateTime?
```

### Coleções MongoDB
- `crm_contacts` — com index composto em `(AccountId, TenantPrefix)`
- `crm_companies` — com index composto em `(AccountId, TenantPrefix)`
- Ambas expostas como propriedades no `MongoContext`
- Indexes criados em `MongoIndexInitializer`

### Serviços (criar em `src/Triad.Io.Api/Services/`)
- `CrmContactService` com: `CreateAsync`, `UpdateAsync`, `DeleteAsync`, `GetByIdAsync`, `ListAsync(page, pageSize, search)`
- `CrmCompanyService` com os mesmos métodos

### Endpoints (criar `src/Triad.Io.Api/Controllers/CrmController.cs`)

```
POST   /api/crm/contacts           → 201 Created
GET    /api/crm/contacts           → 200 OK (paginado, ?page=1&q=busca)
GET    /api/crm/contacts/{id}      → 200 OK / 404
PUT    /api/crm/contacts/{id}      → 200 OK / 404
DELETE /api/crm/contacts/{id}      → 204 No Content / 404

POST   /api/crm/companies          → 201 Created
GET    /api/crm/companies          → 200 OK (paginado)
GET    /api/crm/companies/{id}     → 200 OK / 404
PUT    /api/crm/companies/{id}     → 200 OK / 404
DELETE /api/crm/companies/{id}     → 204 No Content / 404
```

### Enforcement de limite Basic
No `CrmContactService.CreateAsync`, verificar assinatura ativa do tenant. Se plano Basic e `count(crm_contacts) >= 500`, retornar erro de negócio. Controller deve mapear para `402 Payment Required` com body `{ "error": "contact_limit_reached", "upgradeRequired": "pro" }`.

### Contratos (criar em `src/Triad.Io.Api/Contracts/Crm/`)
- `CreateContactRequest`, `UpdateContactRequest`, `ContactResponse`
- `CreateCompanyRequest`, `UpdateCompanyRequest`, `CompanyResponse`

## Critérios de aceite

- [x] Entidades `Contact` e `CrmCompany` criadas em `Triad.Io.Domain`
- [x] Collections `crm_contacts` e `crm_companies` criadas no `MongoContext`
- [x] Indexes compostos `(AccountId, TenantPrefix)` registrados no `MongoIndexInitializer`
- [x] `CrmContactService` e `CrmCompanyService` implementados com paginação (limit 50)
- [x] `CrmController` com 10 endpoints (5 para contatos, 5 para empresas)
- [x] Todos os endpoints requerem `[Authorize]` e filtram por tenant
- [x] Limite de 500 contatos para plano Basic enforçado no service
- [x] Retorno `402` com `upgradeRequired: "pro"` ao ultrapassar o limite Basic
- [x] Queries nunca retornam dados de outro tenant

## Contexto

- Convenções de entidade: `knowledge/conventions/backend.md`
- Convenções MongoDB: `knowledge/conventions/mongodb.md`
- Padrão de service existente: `src/Triad.Io.Api/Services/ChatMongoAccessService.cs`
- Padrão de controller existente: `src/Triad.Io.Api/Controllers/ChatController.cs`
