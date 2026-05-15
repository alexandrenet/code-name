# Convenções — MongoDB

## Nomes de coleções

- `snake_case` no plural
- Exemplos: `accounts`, `users`, `account_menu_items`, `registration_requests`
- Collections custom por tenant: `{prefix}_{accountId}_{nome}` (lowercase, hífens e underscores)

## Schema de entidades

### Campos obrigatórios em toda entidade
```
Id              string (GUID)     chave primária
CreatedAtUtc    DateTime          criação (UTC)
UpdatedAtUtc    DateTime?         última atualização (UTC, nullable)
```

### Campos adicionais em entidades tenant-scoped
```
AccountId       string            ID da conta
TenantPrefix    string            prefixo do tenant
```

## Indexes

- Criar indexes compostos em `(AccountId, TenantPrefix)` para coleções tenant-scoped
- Indexes únicos: email, documento (onde aplicável)
- TTL indexes para dados temporários:
  - `email_verification_codes`: 15 minutos
  - `password_reset_requests`: 1 hora
- Todos os indexes criados por migrações versionadas aplicadas pelo `MongoMigrationRunner`
- Cada migração deve ser idempotente e registrada em `schema_migrations`

## Queries

- Sempre filtrar por tenant em entidades tenant-scoped
- Usar `FilterDefinitionBuilder<T>` tipado
- Projetar apenas campos necessários
- Limit de 50 documentos em queries paginadas
- Nunca `find({})` sem filtro em coleções tenant-scoped

## Segurança

- Operadores perigosos proibidos: `$where`, `$function`, `$accumulator`
- Campos de sistema proibidos na atualização: `_id`, `AccountId`, `TenantPrefix`, `CreatedAtUtc`
- `UpdatedAtUtc` sempre injetado automaticamente no update

## MongoContext

- Toda coleção exposta como propriedade pública tipada
- Collections tenant-custom via método `GetTenantGeneratedArtifacts(tenantPrefix)`
- Nunca instanciar `IMongoClient` fora do `MongoContext`

## Seeds e bootstrap versionados

Seeds executados por migrações idempotentes se dados não existem:
1. Planos de assinatura (Basic, Pro, Enterprise)
2. Agente "Basic Assistant"
3. Usuário administrador (`admin@triad-io.local`)

O `mongo-init.js` não é fonte de verdade para schema, índices ou dados base. Ele deve permanecer apenas como smoke check/manual helper.
