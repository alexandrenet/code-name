---
id: TASK-062
title: Notificações in-app com Blazor Server SignalR
status: done
agent: fullstack
priority: high
phase: 10
created: 2026-05-12
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Implementar um sistema de notificações in-app com sino no AppBar. O backend persiste notificações
e as marca como lidas. O frontend exibe contagem de não lidas e lista em dropdown, com
atualização via polling a cada 30 segundos usando o ciclo de vida Blazor nativo.

## Backend

### Entidade `AppNotification`
Coleção: `app_notifications`

```csharp
public class AppNotification
{
    public string Id { get; set; }
    public string TenantPrefix { get; set; }
    public string UserId { get; set; }
    public string Title { get; set; }
    public string Body { get; set; }
    public string Category { get; set; }   // ex: "deal", "order", "team"
    public string LinkUrl { get; set; }    // rota interna opcional
    public bool Read { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

Índice em `(UserId, Read, CreatedAt DESC)`. TTL de 30 dias em `CreatedAt`.

### Serviço `NotificationService`

```csharp
public interface INotificationService
{
    Task CreateAsync(string userId, string tenantPrefix, string title,
                     string body, string category, string linkUrl = null);
    Task<List<AppNotification>> GetUnreadAsync(string userId, string tenantPrefix);
    Task MarkReadAsync(string notificationId, string userId);
}
```

### Endpoints

**`GET /api/notifications`** — Lista não lidas do usuário autenticado (máximo 20)

**`POST /api/notifications/{id}/read`** — Marca notificação como lida
- Valida que a notificação pertence ao `UserId` do token

### Pontos de criação automática

Injetar `INotificationService` e criar notificação em:
- `CrmDealService.UpdateStageAsync` (Won) → "Deal ganho: {DealTitle}"
- `SalesOrderService.ConfirmAsync` → "Pedido confirmado: #{OrderNumber}"
- `AccountController.InviteUser` → "Novo membro convidado: {email}" (para Admin)

## Frontend

### `NotificationBell.razor`
`src/Triad.Io.Web/Components/Shared/NotificationBell.razor`

**Comportamento:**
- `MudIconButton` com `MudBadge` mostrando contagem de não lidas (oculto se 0)
- Clique abre `MudMenu` ou `MudPopover` com lista das últimas 20 notificações
- Cada item: ícone por categoria, título, body truncado a 80 chars, timestamp relativo ("há 5 min")
- Clique no item: marca como lida + navega para `LinkUrl` se presente
- "Marcar todas como lidas" no rodapé do dropdown

**Polling:**
- `OnInitializedAsync`: carrega notificações iniciais
- `System.Threading.Timer` a cada 30s chama `RefreshAsync()` → `StateHasChanged()`
- `IDisposable.Dispose()` para o timer ao destruir o componente

### Integração no AppBar
Adicionar `<NotificationBell />` no `MainLayout.razor` dentro do `MudAppBar`, antes do botão de perfil.

## Critérios de aceite

- [ ] Coleção `app_notifications` com índice e TTL de 30d
- [ ] `GET /api/notifications` retorna apenas não lidas do usuário autenticado
- [ ] `POST /api/notifications/{id}/read` valida ownership antes de marcar
- [ ] Notificações criadas automaticamente em deal.won, order.confirmed, user.invite
- [ ] `NotificationBell.razor` exibe MudBadge com contagem de não lidas
- [ ] Dropdown lista notificações com ícone por categoria e timestamp relativo
- [ ] Polling a cada 30s com Timer descartado no Dispose
- [ ] "Marcar todas como lidas" funcional
- [ ] Componente integrado no AppBar do MainLayout

## Dependências

- TASK-028 (CrmDealService), TASK-029 (AccountController), TASK-037 (SalesOrderService)
