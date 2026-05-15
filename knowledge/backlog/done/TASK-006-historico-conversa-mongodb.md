---
id: TASK-006
title: Persistir histórico de conversa no MongoDB
status: done
agent: backend-dev
priority: high
created: 2026-05-12
updated: 2026-05-12
session: SESSION-2026-05-12-23-30
---

## Objetivo
O histórico do chat é armazenado apenas em session ASP.NET Core (memória), sendo perdido ao expirar a sessão ou reiniciar o servidor. Persistir o histórico no MongoDB por tenant+usuário, com limite de 100 mensagens por conversa.

## Critérios de aceite
- [x] Nova coleção `chat_histories` no MongoDB
- [x] Entidade `ChatHistory` em `Triad.Io.Domain` com campos: Id, AccountId, TenantPrefix, UserId, AgentId, Messages (lista), CreatedAtUtc, UpdatedAtUtc
- [x] Cada mensagem: Role (user/assistant), Content, TimestampUtc, IsError, QuickReplies
- [x] Novo endpoint `GET /api/chat/history/{agentId}` retorna histórico do usuário para aquele agente
- [x] ChatController salva cada mensagem (user + assistant) após cada interação
- [x] Web carrega histórico da API na abertura do chat (substituindo a session local)
- [x] Limite de 100 mensagens por conversa (truncar as mais antigas)
- [x] Índices: (AccountId, TenantPrefix, UserId, AgentId) único para localizar conversa

## Contexto
- `src/Triad.Io.Api/Infrastructure/Mongo/MongoContext.cs` — adicionar collection ChatHistories
- `src/Triad.Io.Api/Infrastructure/Mongo/MongoIndexInitializer.cs` — adicionar índice
- `src/Triad.Io.Api/Controllers/ChatController.cs` — integrar persistência
- `src/Triad.Io.Web/Controllers/DashboardController.cs` — carregar histórico da API
- `src/Triad.Io.Web/Services/ApiGateway.cs` — adicionar método GetChatHistoryAsync
- Convenções: `knowledge/conventions/backend.md`, `knowledge/conventions/mongodb.md`

## Log de implementação

**Data:** 2026-05-12  
**Agente:** backend-dev

### Arquivos criados
- `src/Triad.Io.Domain/Chat/ChatHistory.cs` — entidade `ChatHistory` (herda `TenantScopedEntity`), `ChatMessage` e `ChatMessageQuickReply`

### Arquivos modificados
- `src/Triad.Io.Api/Infrastructure/Mongo/MongoContext.cs` — adicionado `IMongoCollection<ChatHistory> ChatHistories`
- `src/Triad.Io.Api/Infrastructure/Mongo/MongoIndexInitializer.cs` — adicionado índice único composto `(AccountId, TenantPrefix, UserId, AgentId)` na coleção `chat_histories`
- `src/Triad.Io.Api/Controllers/ChatController.cs` — adicionado `GET /api/chat/history/{agentId}` e persistência via `PersistMessagesAsync` (upsert + `$push $each $slice -100`) após cada interação no `POST /api/chat/send`
- `src/Triad.Io.Web/Services/ApiGateway.cs` — adicionado `GetChatHistoryAsync(token, agentId)` com contrato privado `ChatHistoryItemContract`
- `src/Triad.Io.Web/Controllers/DashboardController.cs` — `GET Chat()` substituído para carregar histórico da API (`GetChatHistoryAsync`); session mantida apenas como cache local da requisição

### Decisões de implementação
- `PersistMessagesAsync` usa `UpdateOneAsync` com `IsUpsert = true` e `PushEach(..., slice: -100)` para manter limite de 100 mensagens por conversa
- `SetOnInsert` garante que `AccountId`, `TenantPrefix`, `UserId`, `AgentId` e `CreatedAtUtc` só sejam gravados na criação
- Welcome message não é persistida no MongoDB — inserida apenas localmente quando o histórico retorna vazio
- `ExtractResponseText` usa reflexão sobre o tipo anônimo de `ExecuteConfirmationAsync` para capturar o texto antes de retornar

### Build
- `Triad.Io.Api`: 0 erros, 0 avisos
- `Triad.Io.Web`: 0 erros, 0 avisos

## Revisão

**Data:** 2026-05-12
**Revisor:** @reviewer
**Resultado:** APROVADO com ressalvas

### Itens aprovados

- **Entidade `ChatHistory`** herda corretamente de `TenantScopedEntity` (AccountId + TenantPrefix + Id + CreatedAtUtc + UpdatedAtUtc) — segue convenção de domínio.
- **`ChatMessage` e `ChatMessageQuickReply`** com campos completos: Role, Content, IsError, TimestampUtc, QuickReplies — estrutura limpa e sem dependências externas no Domain.
- **`MongoContext.ChatHistories`** exposto como propriedade pública tipada — segue padrão do contexto.
- **Índice único composto `(AccountId, TenantPrefix, UserId, AgentId)`** criado via `MongoIndexInitializer` no startup — correto. Garante no máximo um documento por combinação tenant+usuário+agente.
- **Tenant isolation no `GET /api/chat/history/{agentId}`**: filtro inclui `AccountId == tenantId` e `UserId == userId` — correto. Nenhum usuário acessa histórico de outro.
- **Tenant isolation no `PersistMessagesAsync`**: filtro de upsert inclui `AccountId`, `UserId` e `AgentId`; `SetOnInsert` popula `TenantPrefix` apenas na criação — correto.
- **Upsert com `PushEach(..., slice: -100)`** garante limite de 100 mensagens mantendo as mais recentes — correto conforme spec.
- **`SetOnInsert` para campos imutáveis** (`AccountId`, `TenantPrefix`, `UserId`, `AgentId`, `CreatedAtUtc`) — impede sobrescrita acidental em updates subsequentes, segue convenção MongoDB do projeto.
- **`GET Chat()` no DashboardController** carrega histórico da API antes de exibir a view; welcome message inserida apenas localmente quando o histórico retorna vazio — decisão correta e bem documentada.
- **`GetChatHistoryAsync` no ApiGateway** com contrato privado `ChatHistoryItemContract` — padrão consistente com o restante do serviço.
- **Nenhum stack trace exposto** em respostas ao cliente — verificado.
- **Coleção nomeada `chat_histories`** — snake_case plural, conforme convenção MongoDB.

### Ressalvas (não-bloqueadores)

#### 1. `ExtractResponseText` usa reflexão sobre tipo anônimo
`ChatController.cs` linha 250:
```csharp
var prop = result.GetType().GetProperty("response") ?? result.GetType().GetProperty("Response");
return prop?.GetValue(result)?.ToString() ?? string.Empty;
```
O método `ExecuteConfirmationAsync` retorna `object` (tipo anônimo) e `ExtractResponseText` o inspeciona via reflexão para extrair o campo `response`. Isso é frágil: se o nome do campo for alterado em `BuildResponse`, a reflexão silenciosamente retorna `string.Empty` e a mensagem do assistente não é persistida no MongoDB. Recomendado criar um record/struct nomeado (`ChatResponseDto`) como tipo de retorno de `ExecuteConfirmationAsync` para eliminar a reflexão.

#### 2. `PersistMessagesAsync` persiste mensagens de confirmação com `IsError = false` independente do resultado
Nas linhas 150-151, ao executar uma confirmação, o `assistantMessage` é `confirmText` (extraído via reflexão, pode ser `string.Empty` se falhar). Se a reflexão retornar vazio, o par user+assistant é persistido com `Content = ""` no assistente. Pouco impacto no estado atual, mas reforça a necessidade do item #1.

#### 3. Convenção de índice: `(AccountId, TenantPrefix, UserId, AgentId)` vs `(AccountId, UserId, AgentId)`
A convenção em `mongodb.md` diz _"criar indexes compostos em (AccountId, TenantPrefix) para coleções tenant-scoped"_. Incluir `TenantPrefix` no índice único da `chat_histories` está correto para consistência, mas `TenantPrefix` é derivado de `AccountId` (relação 1:1 por design). O índice funciona corretamente e a decisão é defensiva; apenas registrar que em eventual migração/rename de prefix seria necessário reindexar.

#### 4. `GetHistory` endpoint não limita o número de mensagens retornadas
`GET /api/chat/history/{agentId}` retorna todas as mensagens do documento (até 100). Considerando que o payload pode ter 100 mensagens completas com QuickReplies, o response pode ser volumoso. Recomendado documentar ou adicionar parâmetro `?limit=N` em iteração futura. Sem impacto bloqueante no MVP.

#### 5. `agentId` não é validado contra acesso do tenant no `GET /api/chat/history/{agentId}`
O endpoint valida `tenantId` e `userId` mas não verifica se o `agentId` informado pertence a um agente visível para o tenant. Um usuário autenticado pode consultar histórico de qualquer `agentId` válido (desde que seja o próprio histórico). Impacto real é baixo (o histórico retornado é sempre do próprio usuário), mas recomendado validar o agente no contexto do tenant em iteração futura.

### Ação necessária

Nenhum bloqueador nesta task. As ressalvas #1 e #2 formam um item de melhoria de qualidade recomendado para a próxima iteração (refatorar `ExecuteConfirmationAsync` para retornar tipo nomeado). As demais são observações de evolução futura. TASK-006 aprovada para merge.
