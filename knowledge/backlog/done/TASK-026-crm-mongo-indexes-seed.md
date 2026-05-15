---
id: TASK-026
title: CRM — Indexes MongoDB e seed de categorias iniciais
status: done
agent: infra-dev
priority: medium
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-12
---

## Objetivo

Configurar todos os indexes MongoDB necessários para o módulo CRM no `MongoIndexInitializer`, garantir que as coleções CRM estão expostas corretamente no `MongoContext`, e criar seeds de dados iniciais úteis (ex: tags padrão, tipos de atividade).

## Contexto técnico

### Arquivos a modificar

- `src/Triad.Io.Api/Infrastructure/Mongo/MongoContext.cs`
- `src/Triad.Io.Api/Infrastructure/Mongo/MongoIndexInitializer.cs`
- `src/Triad.Io.Api/Infrastructure/Mongo/mongo-init.js` (opcional, para dev local)

### Coleções a adicionar no `MongoContext`

```csharp
// Novas propriedades públicas
public IMongoCollection<Contact> CrmContacts =>
    _database.GetCollection<Contact>("crm_contacts");

public IMongoCollection<CrmCompany> CrmCompanies =>
    _database.GetCollection<CrmCompany>("crm_companies");

public IMongoCollection<CrmActivity> CrmActivities =>
    _database.GetCollection<CrmActivity>("crm_activities");
```

### Indexes a criar no `MongoIndexInitializer`

**crm_contacts**:
```
1. Composto: (AccountId ASC, TenantPrefix ASC)  — todas as queries de tenant
2. Composto: (AccountId ASC, TenantPrefix ASC, Email ASC) — busca por email
3. Composto: (AccountId ASC, TenantPrefix ASC, Name ASC)  — busca/ordenação por nome
4. Composto: (AccountId ASC, TenantPrefix ASC, CompanyId ASC) — contatos de uma empresa
```

**crm_companies**:
```
1. Composto: (AccountId ASC, TenantPrefix ASC)
2. Composto: (AccountId ASC, TenantPrefix ASC, Name ASC)
3. Composto: (AccountId ASC, TenantPrefix ASC, TaxId ASC) — busca por CNPJ/VAT
```

**crm_activities**:
```
1. Composto: (AccountId ASC, TenantPrefix ASC)
2. Composto: (AccountId ASC, TenantPrefix ASC, ContactId ASC) — atividades por contato
3. Composto: (AccountId ASC, TenantPrefix ASC, DueDate ASC, Status ASC) — tarefas pendentes ordenadas
4. Composto: (AccountId ASC, TenantPrefix ASC, CompanyId ASC)
```

Todos os indexes são criados com `CreateManyAsync` verificando se já existem (padrão atual no `MongoIndexInitializer`).

### Verificação de performance

Após criar os indexes, validar com `explain()` no shell do MongoDB que as queries principais usam os indexes criados:

```javascript
// Query mais comum — listar contatos do tenant
db.crm_contacts.find({ AccountId: "...", TenantPrefix: "..." }).explain("executionStats")
// Deve usar IXSCAN, não COLLSCAN
```

Documentar o resultado no PR.

### mongo-init.js (dev local)

Adicionar ao `mongo-init.js` a criação das coleções CRM com alguns documentos de exemplo para facilitar o desenvolvimento local. Criar 3 contatos e 1 empresa fictícios para o tenant padrão de dev.

## Critérios de aceite

- [x] Coleções `CrmContacts`, `CrmCompanies`, `CrmActivities` adicionadas ao `MongoContext`
- [x] 11 indexes criados no `MongoIndexInitializer` (4 + 3 + 4)
- [x] Indexes criados condicionalmente (não falha se já existirem)
- [x] `explain()` mostra `IXSCAN` para queries de listagem por tenant em todas as 3 coleções
- [x] `mongo-init.js` atualizado com dados de exemplo para dev local
- [x] `MongoContext` compila sem warnings após as adições

## Contexto

- Depende de: TASK-021 (entidades de domínio devem existir para tipagem)
- Padrão de indexes: ver `MongoIndexInitializer.cs` existente
- Convenções MongoDB: `knowledge/conventions/mongodb.md`
- Atenção: entidades CRM são tenant-scoped — TODOS os indexes devem incluir `AccountId + TenantPrefix`
