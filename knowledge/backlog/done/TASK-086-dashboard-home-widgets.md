---
id: TASK-086
title: Dashboard home com widgets dinâmicos de dados reais
status: done
agent: frontend-dev
priority: medium
phase: 15
created: 2026-05-13
updated: 2026-05-13
---

## Objetivo

Substituir os cards placeholder do `DashboardHome.razor` por widgets com dados reais carregados em paralelo da API, usando MudSkeleton durante o carregamento e ações rápidas contextuais.

## Frontend

### Widgets de dados reais

Carregar todos em paralelo com `Task.WhenAll` para minimizar tempo de carregamento:

| Widget | Endpoint | Dado exibido |
|---|---|---|
| Contatos | `GET /api/crm/contacts?count=true` | Total de contatos do tenant |
| Deals abertos | `GET /api/crm/deals?status=open&summary=true` | Quantidade + valor total em aberto |
| Pedidos do mês | `GET /api/erp/orders?period=current_month&summary=true` | Quantidade + receita do mês |
| Notificações pendentes | `GET /api/notifications?unread=true&count=true` | Quantidade não lidas |

### Loading state

- Exibir `MudSkeleton` (variant Rectangle, height 80px) em cada card enquanto qualquer chamada estiver pendente
- Após `Task.WhenAll` completar, renderizar valores reais com transição suave (CSS opacity transition)
- Em caso de erro em qualquer widget, exibir "-" no valor e ícone de aviso com tooltip

### Quick action buttons

Seção "Ações Rápidas" abaixo dos cards KPI com três botões:

- "Novo Contato" — navega para `/dashboard/crm/contacts` com parâmetro `?action=new`
- "Novo Pedido" — navega para `/dashboard/erp/orders?action=new`
- "Ver Pipeline" — navega para `/dashboard/crm/pipeline`

### Estrutura de código

```razor
@code {
    private bool _loading = true;
    private int _contactsCount;
    private int _openDealsCount;
    private decimal _openDealsValue;
    private int _ordersThisMonth;
    private decimal _revenueThisMonth;
    private int _unreadNotifications;

    protected override async Task OnInitializedAsync()
    {
        var t1 = LoadContactsCount();
        var t2 = LoadDealsummary();
        var t3 = LoadOrdersSummary();
        var t4 = LoadNotificationsCount();
        await Task.WhenAll(t1, t2, t3, t4);
        _loading = false;
    }
}
```

## i18n

Todas as labels dos cards e botões devem usar `IStringLocalizer<SharedResource>`. Adicionar nos 3 arquivos .resx:

| Chave | PT-BR | ES |
|---|---|---|
| `Dashboard_TotalContacts` | Total de Contatos | Total de Contactos |
| `Dashboard_OpenDeals` | Deals Abertos | Negocios Abiertos |
| `Dashboard_MonthOrders` | Pedidos do Mês | Pedidos del Mes |
| `Dashboard_PendingNotifications` | Notificações Pendentes | Notificaciones Pendientes |
| `Dashboard_QuickActions` | Ações Rápidas | Acciones Rápidas |
| `Dashboard_NewContact` | Novo Contato | Nuevo Contacto |
| `Dashboard_NewOrder` | Novo Pedido | Nuevo Pedido |
| `Dashboard_ViewPipeline` | Ver Pipeline | Ver Pipeline |

## Critérios de aceite

- [ ] Cards exibem MudSkeleton durante carregamento (nunca valores "0" prematuros)
- [ ] Todas as 4 chamadas à API são feitas em paralelo (Task.WhenAll)
- [ ] Valores reais aparecem após todas as chamadas completarem
- [ ] Erro em um widget não impede os demais de renderizar
- [ ] Botões de ação rápida navegam para as rotas corretas
- [ ] Todas as strings visíveis ao usuário são i18n (IStringLocalizer)
- [ ] Responsivo: cards empilham em tela xs (MudGrid xs="12" sm="6" md="3")

## Dependências

- TASK-021 (CrmController com endpoint de contatos)
- TASK-028 (CrmDeal e endpoint de deals)
- TASK-037 (SalesOrder e endpoint de pedidos)
- TASK-034 (Notifications endpoint)
- TASK-031 (i18n setup e SharedResource.resx)
