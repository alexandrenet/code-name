---
id: TASK-034
title: Notificações in-app (Bell menu)
status: done
agent: fullstack
priority: medium
phase: 4
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Implementar um sistema de notificações in-app com ícone de sino no AppBar do dashboard. Notificações são geradas internamente pelo backend para eventos relevantes (limite de plano próximo, convite aceito, deal ganho no CRM). O usuário visualiza as últimas não lidas em um popover e pode acessar o histórico completo em uma página dedicada.

## Backend

### Entidade de domínio (`src/Triad.Io.Domain/Notifications/`)

**Notification** (tenant-scoped):
```
Id              string (GUID)
AccountId       string
TenantPrefix    string
UserId          string
Title           string
Body            string
Type            enum: Info | Warning | Success | Error
IsRead          bool
Link            string?         ← URL de navegação opcional
CreatedAtUtc    DateTime
```

### MongoDB

Coleção `notifications`:
- Index: `(AccountId, TenantPrefix, UserId, IsRead)`
- Index: `(AccountId, TenantPrefix, UserId, CreatedAtUtc)` DESC
- TTL: 90 dias em `CreatedAtUtc`

### Serviço

`NotificationService`:
- `CreateAsync(notification)` — uso interno por outros services
- `MarkReadAsync(id, tenantContext)`
- `MarkAllReadAsync(userId, tenantContext)`
- `GetUnreadAsync(userId, tenantContext, limit: 20)`
- `GetRecentAsync(userId, tenantContext, page, pageSize)`

### Controller

`NotificationsController` em `/api/notifications` com `[Authorize]`:

```
GET    /api/notifications                          → 200 OK (recentes, paginado)
GET    /api/notifications/unread/count             → 200 OK { "count": 5 }
POST   /api/notifications/{id}/read               → 204 No Content
POST   /api/notifications/read-all                → 204 No Content
```

### Geração automática de notificações

Integrar `NotificationService.CreateAsync` nos seguintes pontos:

1. **Limite de plano próximo** — ao criar um contato, se a contagem ultrapassar 80% do limite do plano Basic, criar notificação `Warning` para todos os usuários do tenant: "Você está usando X% do limite de contatos do plano Basic."
2. **Convite aceito** — após aceite de convite de usuário (TASK-029), criar notificação `Info` para o usuário que enviou o convite: "João Silva aceitou seu convite."
3. **Deal ganho** — após marcar um deal como Won no CRM, criar notificação `Success` para o responsável: "Deal '{nome}' marcado como ganho."

## Frontend

### Bell icon no AppBar

Em `src/Triad.Io.Web/Components/Layout/MainLayout.razor`, adicionar entre o botão de tema e o avatar:

```razor
<MudBadge Content="@_unreadCount" Color="Color.Error" Overlap="true" Visible="@(_unreadCount > 0)">
    <MudIconButton Icon="@Icons.Material.Filled.Notifications"
                   Color="Color.Inherit"
                   OnClick="@ToggleNotificationsMenu" />
</MudBadge>
```

**MudMenu ou MudPopover** exibindo as últimas 5 notificações não lidas:
- `MudListItem` para cada notificação: ícone por Type (Info/Warning/Success/Error), Title em negrito, Body truncado a 80 chars, tempo relativo ("há 2 horas")
- Clicar em item com `Link` não nulo navega para o link e marca como lida
- "Marcar todas como lidas" (botão no topo do menu)
- "Ver todas" link no rodapé do menu → `/dashboard/notifications`

**Polling de unread count:** usar `System.Threading.Timer` no `OnInitializedAsync` para chamar `GetUnreadCountAsync` a cada 60 segundos e atualizar o badge. Cancelar o timer no `Dispose`.

### Página de notificações

`src/Triad.Io.Web/Components/Pages/NotificationsPage.razor` com `@page "/dashboard/notifications"`:
- `MudText Typo="Typo.h5"` "Notificações" + botão "Marcar todas como lidas" (direita)
- `MudList` paginada com todas as notificações (lidas e não lidas)
- Notificações não lidas com fundo levemente destacado (`Class="mud-theme-primary"` ou equivalente)
- Paginação padrão (25 por página)

### ApiGateway — novos métodos

```csharp
Task<List<NotificationResponse>> GetNotificationsAsync(string token, int page = 1);
Task<int> GetUnreadNotificationCountAsync(string token);
Task<bool> MarkNotificationReadAsync(string token, string id);
Task<bool> MarkAllNotificationsReadAsync(string token);
```

## Critérios de aceite

- [ ] Entidade `Notification` criada em `Triad.Io.Domain/Notifications/`
- [ ] Coleção `notifications` com 2 indexes + TTL de 90 dias
- [ ] `NotificationService` implementado com todos os métodos
- [ ] 4 endpoints em `NotificationsController`
- [ ] Notificação automática gerada em: limite 80%, convite aceito, deal ganho
- [ ] Bell icon com `MudBadge` no AppBar mostrando count não lidas
- [ ] Popover com últimas 5 não lidas e opções "marcar todas" e "ver todas"
- [ ] Badge some quando `_unreadCount == 0`
- [ ] Tempo relativo exibido em cada item ("há X horas")
- [ ] Polling a cada 60s atualiza o badge sem reload da página
- [ ] `NotificationsPage.razor` com lista paginada e destaque para não lidas
- [ ] Clicar em notificação com link navega e marca como lida
- [ ] ApiGateway com 4 novos métodos

## Dependências

- TASK-029 (convites de usuário, para trigger de notificação)
- TASK-028 (deals CRM, para trigger de notificação de deal ganho)
- `knowledge/conventions/backend.md`, `knowledge/conventions/frontend.md`
