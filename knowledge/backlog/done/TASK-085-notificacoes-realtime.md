---
id: TASK-085
title: Notificações em tempo real via SignalR
status: done
agent: fullstack
priority: medium
phase: 15
created: 2026-05-13
updated: 2026-05-13
---

## Objetivo

Entregar notificações push em tempo real ao usuário conectado usando SignalR, substituindo o polling periódico existente por push server-side para eventos críticos.

## Backend

### Hub

- `NotificationHub : Hub` em `/hubs/notifications`
- Override `OnConnectedAsync`: registrar `Context.ConnectionId` no `UserConnectionMap` por userId (extraído do JWT claim)
- Override `OnDisconnectedAsync`: remover do `UserConnectionMap`

### UserConnectionMap

- `UserConnectionMap` — singleton `ConcurrentDictionary<string, HashSet<string>>` (userId → set de connectionIds, suporta múltiplas tabs)
- Injetar via DI como singleton

### INotificationPusher

```csharp
public interface INotificationPusher
{
    Task PushAsync(string userId, string eventType, object payload);
}
```

- Implementação `SignalRNotificationPusher`: resolve `IHubContext<NotificationHub>`, busca connectionIds do `UserConnectionMap`, chama `Clients.Clients(connectionIds).SendAsync("notification", ...)`
- Registrar como singleton em Program.cs

### Eventos que disparam notificação push

| Evento | Controller / Service | Payload |
|---|---|---|
| Nova ordem criada | `ErpController.CreateOrder` | `{ type: "new_order", orderId, orderNumber }` |
| Novo contato CRM | `CrmController.CreateContact` | `{ type: "new_contact", contactId, contactName }` |
| Deal mudou de estágio | `CrmController.UpdateDeal` | `{ type: "deal_moved", dealId, dealTitle, newStage }` |

- Injetar `INotificationPusher` nos controllers acima e chamar após operação bem-sucedida (fire-and-forget com `_ = pusher.PushAsync(...)`)
- Persistir notificação na collection `Notifications` (já existe em MongoContext) antes do push

### Program.cs

```csharp
builder.Services.AddSignalR();
app.MapHub<NotificationHub>("/hubs/notifications");
```

## Frontend

### NotificationsPage.razor

- Página `/dashboard/notifications` listando histórico de notificações do usuário
- Estabelecer `HubConnection` ao montar; receber evento `"notification"` e adicionar ao topo da lista sem reload
- Marcar como lida ao clicar (chama `POST /api/notifications/{id}/read`)

### MainLayout.razor — sino de notificações

- Componente `NotificationBell.razor` já existente (TASK-062/034): atualizar badge count em tempo real ao receber evento SignalR em vez de apenas polling
- Conectar ao mesmo `HubConnection` gerenciado por um `NotificationHubService` singleton de escopo (Scoped) injetado no layout

## i18n

Adicionar as seguintes chaves em todos os 3 arquivos .resx:

| Chave | PT-BR | ES |
|---|---|---|
| `Notif_NewOrder` | Nova ordem criada: #{0} | Nueva orden creada: #{0} |
| `Notif_NewContact` | Novo contato adicionado: {0} | Nuevo contacto añadido: {0} |
| `Notif_DealMoved` | Deal "{0}" movido para {1} | Negocio "{0}" movido a {1} |

## Critérios de aceite

- [ ] Ao criar uma ordem, o usuário recebe notificação push sem recarregar a página
- [ ] Ao criar um contato CRM, o sino do NavBar incrementa em tempo real
- [ ] Ao mover um deal de estágio, notificação aparece na NotificationsPage
- [ ] Múltiplas tabs do mesmo usuário recebem a notificação simultaneamente
- [ ] Desconexão e reconexão do Hub tratadas graciosamente (HubConnectionState)
- [ ] Strings i18n usadas em todos os textos exibidos ao usuário

## Dependências

- TASK-034 (Notification entity e collection Notifications)
- TASK-062 (NotificationBell.razor existente)
- TASK-037 (ErpController CreateOrder)
- TASK-028 (CrmController UpdateDeal)
