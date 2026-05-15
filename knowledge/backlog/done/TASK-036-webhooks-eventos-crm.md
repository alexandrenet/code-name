---
id: TASK-036
title: Webhooks para eventos CRM
status: done
agent: backend-dev
priority: low
phase: 4
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Permitir que tenants do plano Pro/Enterprise registrem URLs de webhook para receber notificações HTTP em tempo real quando ocorrem eventos no CRM (criação/edição/exclusão de contatos, deals ganhos). Cada chamada é assinada com HMAC-SHA256 para verificação de autenticidade pelo receptor.

## Backend

### Entidade de domínio (`src/Triad.Io.Domain/Integrations/`)

**WebhookSubscription** (tenant-scoped):
```
Id              string (GUID)
AccountId       string
TenantPrefix    string
Url             string          ← URL de destino HTTPS
Events          string[]        ← ex: ["contact.created", "deal.won"]
SecretKey       string          ← gerado na criação, usado para HMAC-SHA256
IsActive        bool
CreatedAtUtc    DateTime
```

**Eventos suportados:**
- `contact.created`, `contact.updated`, `contact.deleted`
- `deal.won`, `deal.created`, `deal.updated`

### Serviço

`WebhookService`:
- `RegisterAsync(request, tenantContext)` — gera `SecretKey` aleatório (32 bytes hex)
- `DeleteAsync(id, tenantContext)`
- `ListAsync(tenantContext)`
- `DispatchAsync(event, payload, tenantContext)` — fire-and-forget; não aguardar; não propagar exceção ao caller

**DispatchAsync — implementação:**
1. Buscar todas as subscriptions ativas do tenant que incluem o `event` na lista `Events`
2. Para cada subscription: serializar `payload` como JSON, calcular `X-Triad-Signature: sha256={hmac-sha256(secretKey, body)}`
3. Enviar `HTTP POST` com `Content-Type: application/json` e o header de assinatura
4. Timeout de 10 segundos por chamada
5. Falhas (timeout, HTTP 4xx/5xx) devem ser logadas (`ILogger`) mas não devem lançar exceção — a operação principal do CRM não pode falhar por causa do webhook

**Injeção:** usar `IHttpClientFactory` para criar o cliente HTTP. Registrar `WebhookService` como `Scoped`.

### Integração no CrmController

Após cada operação bem-sucedida (retorno 201/200/204), disparar `webhookService.DispatchAsync` sem await:

```csharp
// Exemplo em CreateContact
_ = _webhookService.DispatchAsync("contact.created", contactResponse, tenantCtx);
```

Cobrir: criar contato, atualizar contato, deletar contato, criar deal, atualizar deal (incluindo mudança para Won).

### Controller

`WebhooksController` em `/api/webhooks` com `[Authorize]` e `[RequiresPlan("pro")]`:

```
GET    /api/webhooks                    → 200 OK (lista de subscriptions do tenant)
POST   /api/webhooks                    → 201 Created (registrar nova subscription)
PUT    /api/webhooks/{id}               → 200 OK / 404
DELETE /api/webhooks/{id}               → 204 / 404
```

`POST` retorna a subscription criada incluindo o `SecretKey` — este é o único momento em que a chave é exposta. `GET` retorna a lista **sem** o campo `SecretKey`.

### MongoDB

Coleção `webhook_subscriptions`:
- Index: `(AccountId, TenantPrefix)`
- Index: `(AccountId, TenantPrefix, IsActive)`

Registrar no `MongoContext` e inicializar indexes no `MongoIndexInitializer`.

## Critérios de aceite

- [ ] Entidade `WebhookSubscription` criada em `Triad.Io.Domain/Integrations/`
- [ ] Coleção `webhook_subscriptions` no `MongoContext` com 2 indexes
- [ ] `WebhookService` implementado com todos os métodos
- [ ] `SecretKey` gerado automaticamente (32 bytes hex) e nunca retornado no `GET`
- [ ] `DispatchAsync` é fire-and-forget — falhas logadas, nunca propagadas
- [ ] Header `X-Triad-Signature: sha256={hmac}` incluído em cada chamada de webhook
- [ ] Timeout de 10s por chamada outbound
- [ ] `[RequiresPlan("pro")]` em todos os endpoints de `WebhooksController`
- [ ] 4 endpoints CRUD funcionais
- [ ] Dispatch integrado no `CrmController` para os 6 eventos listados
- [ ] Tenant isolation: subscription de um tenant não dispara para eventos de outro
- [ ] `IHttpClientFactory` usado (não instanciar `HttpClient` diretamente)

## Dependências

- TASK-021 (CRUD de contatos deve existir para integrar dispatch)
- TASK-028 (deals CRM para eventos `deal.*`)
- `knowledge/conventions/backend.md`, `knowledge/conventions/mongodb.md`
