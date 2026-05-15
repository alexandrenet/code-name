---
id: TASK-060
title: Webhook outbound para eventos do tenant
status: done
agent: backend-dev
priority: medium
phase: 10
created: 2026-05-12
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Permitir que tenants registrem URLs de webhook para receber notificações em tempo real de eventos
do sistema (contact.created, deal.won, order.confirmed). Cada evento dispara um HTTP POST
com payload JSON assinado via HMAC-SHA256.

## Backend

### Entidade `TenantWebhook`
Coleção: `tenant_webhooks`

```csharp
public class TenantWebhook
{
    public string Id { get; set; }
    public string TenantPrefix { get; set; }
    public string Url { get; set; }
    public List<string> Events { get; set; }  // ex: ["contact.created", "deal.won"]
    public string Secret { get; set; }        // gerado no cadastro, usado para HMAC
    public bool Active { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

### Endpoints

**`POST /api/webhooks`** — Registrar novo webhook
- Requer auth
- Body: `{ url, events[] }`
- Valida URL acessível (HEAD request com timeout 5s)
- Gera `Secret` aleatório (32 bytes hex) e o retorna **apenas uma vez** no response
- Limite: máximo 5 webhooks ativos por tenant — retornar 400 se ultrapassar
- Persiste em `tenant_webhooks`

**`GET /api/webhooks`** — Listar webhooks do tenant
- Retorna lista sem expor o `Secret`

**`DELETE /api/webhooks/{id}`** — Remover webhook
- Valida que pertence ao tenant do caller

### Serviço `WebhookDispatchService`

```csharp
public interface IWebhookDispatchService
{
    Task DispatchAsync(string tenantPrefix, string eventName, object payload);
}
```

- Busca webhooks ativos do tenant que subscrevem o evento
- Serializa payload em JSON
- Calcula assinatura: `HMAC-SHA256(secret, body)` → header `X-Triad-Signature: sha256={hex}`
- HTTP POST para a URL com timeout 10s e retry 1x em falha
- Falhas não propagam exceção para o caller (fire-and-forget via `Task.Run`)
- Registrado como Scoped injetado nos serviços de domínio

### Pontos de disparo

Injetar `IWebhookDispatchService` em:
- `CrmContactService.CreateAsync` → evento `contact.created`
- `CrmDealService.UpdateStageAsync` (quando stage = Won) → evento `deal.won`
- `SalesOrderService.ConfirmAsync` → evento `order.confirmed`

### Payload padrão

```json
{
  "event": "contact.created",
  "tenantPrefix": "ACME",
  "timestamp": "2026-05-12T10:00:00Z",
  "data": { }
}
```

## Critérios de aceite

- [ ] `POST /api/webhooks` cria webhook e retorna secret (uma vez apenas)
- [ ] Limite de 5 webhooks por tenant com erro 400 descritivo
- [ ] `GET /api/webhooks` lista sem expor secret
- [ ] `DELETE /api/webhooks/{id}` remove apenas webhooks do tenant autenticado
- [ ] `WebhookDispatchService.DispatchAsync` assina payload com HMAC-SHA256
- [ ] Header `X-Triad-Signature: sha256={hex}` presente em cada chamada
- [ ] Retry 1x em falha HTTP, timeout 10s, falhas silenciosas para o caller
- [ ] Disparo em `contact.created`, `deal.won`, `order.confirmed`

## Dependências

- TASK-021 (CrmContactService), TASK-028 (CrmDealService), TASK-037 (SalesOrderService)
