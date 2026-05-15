# Convenções — Backend (.NET)

## Estrutura de projeto

```
src/Triad.Io.Api/
  Controllers/      ← endpoints HTTP (thin controllers)
  Services/         ← lógica de negócio
  Contracts/        ← request/response DTOs
  Options/          ← classes de configuração tipada
  Infrastructure/   ← MongoDB, email, etc.
  Security/         ← JWT, hashing
  AI/               ← integração com IA

src/Triad.Io.Domain/
  {Entidade}/       ← modelos de domínio puros, sem dependências
```

## Entidades

- Herdar de `AuditableEntity` (Id, CreatedAtUtc, UpdatedAtUtc?)
- Entidades tenant-scoped herdam de `TenantScopedEntity` (+ AccountId, TenantPrefix)
- `Id` sempre GUID string gerado na criação
- Datas sempre em UTC (`DateTime.UtcNow`)

## MongoDB

- Acesso SEMPRE via `MongoContext` — nunca instanciar `IMongoClient` diretamente
- Filtros sempre incluem `AccountId` + `TenantPrefix` em entidades tenant-scoped
- Sem ORM — queries diretas com `FilterDefinitionBuilder`
- Projections quando apenas alguns campos são necessários
- Limit máximo: 50 documentos por query paginada

## Controllers

- Thin controllers: delegar lógica para services
- Extrair claims via extension methods: `User.GetTenantId()`, `User.GetTenantPrefix()`
- `[Authorize]` em todos os endpoints protegidos
- Retornos semânticos:
  - `200 OK` — sucesso
  - `400 Bad Request` — validação falhou
  - `401 Unauthorized` — não autenticado
  - `403 Forbidden` — sem permissão
  - `404 Not Found` — recurso não encontrado
  - `409 Conflict` — conflito (email duplicado, etc.)
  - `410 Gone` — expirado (código, token)

## Segurança

- Senhas: PBKDF2-HMAC-SHA256, 16-byte salt aleatório, 120.000 iterações
- JWT: HS256, 120 minutos de expiração
- Nunca expor stack traces ou detalhes internos em respostas
- Secrets NUNCA em appsettings.json — usar variáveis de ambiente ou user-secrets

## Nomenclatura

- Classes: PascalCase
- Métodos: PascalCase
- Variáveis locais: camelCase
- Propriedades: PascalCase
- Interfaces: prefixo `I` (ex: `IAiChatClient`)
- Async: sufixo `Async` em todos os métodos assíncronos

## Injeção de dependência

- Serviços stateless: `AddSingleton`
- `MongoContext`: `AddTransient`
- `HttpClient` para integrações externas: `AddHttpClient` com named clients

## Comentários

- Apenas quando o PORQUÊ não é óbvio
- Nunca comentar o QUE o código faz (nomes claros já fazem isso)
