---
id: TASK-022
title: CRM — Atividades e Tarefas por Contato (backend)
status: done
agent: backend-dev
priority: high
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-12
---

## Objetivo

Implementar o registro de atividades e tarefas vinculadas a contatos e empresas. Atividades representam interações passadas (ligação feita, reunião realizada, email enviado). Tarefas são ações futuras com prazo e responsável.

## Contexto técnico

### Entidade de domínio (criar em `src/Triad.Io.Domain/Crm/`)

**CrmActivity** (tenant-scoped):
```
Id              string (GUID)
AccountId       string
TenantPrefix    string
Type            enum: Call | Meeting | Email | Note | Task
Title           string
Description     string?
ContactId       string?        ← FK para Contact
CompanyId       string?        ← FK para CrmCompany
AssignedToUserId string?       ← FK para UserAccount
DueDate         DateTime?      ← apenas para Type = Task
CompletedAt     DateTime?      ← null = pendente
Status          enum: Pending | Completed | Cancelled
CreatedAtUtc    DateTime
UpdatedAtUtc    DateTime?
```

### Coleção MongoDB
- `crm_activities` — index composto em `(AccountId, TenantPrefix)`
- Index adicional em `(AccountId, TenantPrefix, ContactId)` para busca por contato
- Index adicional em `(AccountId, TenantPrefix, DueDate)` para listar tarefas por vencimento
- Exposta no `MongoContext`, indexes no `MongoIndexInitializer`

### Serviço
`CrmActivityService`:
- `CreateAsync(request, tenantContext)`
- `UpdateAsync(id, request, tenantContext)`
- `CompleteAsync(id, tenantContext)` — seta `CompletedAt = UtcNow`, `Status = Completed`
- `DeleteAsync(id, tenantContext)`
- `GetByContactAsync(contactId, tenantContext, page, pageSize)`
- `GetPendingTasksAsync(tenantContext, page, pageSize)` — tarefas não concluídas ordenadas por DueDate

### Endpoints (adicionar ao `CrmController`)

```
POST   /api/crm/activities                          → 201 Created
GET    /api/crm/contacts/{contactId}/activities     → 200 OK (paginado)
GET    /api/crm/activities/tasks/pending            → 200 OK (tarefas pendentes)
PUT    /api/crm/activities/{id}                     → 200 OK / 404
POST   /api/crm/activities/{id}/complete            → 200 OK / 404
DELETE /api/crm/activities/{id}                     → 204 / 404
```

### Contratos
- `CreateActivityRequest`, `UpdateActivityRequest`, `ActivityResponse`
- `ActivityResponse` deve incluir nome do contato (campo desnormalizado ou lookup)

## Critérios de aceite

- [ ] Entidade `CrmActivity` criada em `Triad.Io.Domain`
- [ ] Coleção `crm_activities` no `MongoContext` com 3 indexes
- [ ] `CrmActivityService` implementado com todos os métodos listados
- [ ] 6 endpoints implementados no `CrmController`
- [ ] `GET /api/crm/activities/tasks/pending` ordena por `DueDate` ASC e filtra só `Status = Pending`
- [ ] `POST /complete` é idempotente — não retorna erro se já estiver completo
- [ ] Todos os endpoints filtram por tenant (`AccountId + TenantPrefix`)
- [ ] Não é possível acessar atividade de outro tenant

## Contexto

- Depende de: TASK-021 (entidades Contact e Company devem existir)
- Convenções: `knowledge/conventions/backend.md`, `knowledge/conventions/mongodb.md`
