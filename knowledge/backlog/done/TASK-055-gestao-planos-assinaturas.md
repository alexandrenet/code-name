---
id: TASK-055
title: Gestão de planos e assinaturas self-service
status: done
agent: fullstack
priority: high
phase: 9
created: 2026-05-12
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Criar página de assinatura/upgrade onde o usuário pode ver seu plano atual,
comparar planos e solicitar upgrade. Sem integração de pagamento (fluxo manual por enquanto):
o pedido de upgrade cria um registro e notifica o time via webhook interno.

## Backend

### Endpoints em `AccountController`

`GET /api/account/subscription` — retorna plano atual, limites e uso atual:
```json
{
  "plan": "basic",
  "contactsUsed": 47,
  "contactsLimit": 500,
  "usersUsed": 2,
  "usersLimit": 3,
  "features": ["crm", "erp"],
  "trialEndsAt": null
}
```

`POST /api/account/subscription/upgrade-request` — cria solicitação de upgrade:
Body: `{ "targetPlan": "pro", "notes": "..." }`
Retorna 202 Accepted. Cria notificação interna via `NotificationService`.

### Serviço

Estender `AccountDashboardService` ou criar `SubscriptionService` para calcular uso atual
(count de contacts, count de users).

## Frontend

### `SubscriptionPage.razor`
`@page "/dashboard/subscription"`

**Layout:**
- Card "Plano Atual" — nome, limites, barras de progresso de uso (MudProgressLinear)
- Tabela comparativa de planos (Basic/Pro/Enterprise) com features por linha e check/x
- Botão "Solicitar Upgrade" (abre dialog de confirmação)
- Dialog de confirmação: campo de notas + botão "Enviar solicitação"
- Snackbar de sucesso: "Solicitação enviada! Nossa equipe entrará em contato em breve."

### NavMenu

Adicionar "Assinatura" após "Configurações":
```razor
<MudNavLink Href="/dashboard/subscription" Icon="@Icons.Material.Filled.CreditCard">
    Assinatura
</MudNavLink>
```

## Critérios de aceite
- [ ] `GET /api/account/subscription` retorna plano + uso real do banco
- [ ] `POST /api/account/subscription/upgrade-request` retorna 202
- [ ] SubscriptionPage.razor com plano atual e barras de uso
- [ ] Tabela comparativa de planos
- [ ] Dialog de upgrade com campo de notas
- [ ] NavMenu com link "Assinatura"

## Dependências
- TASK-025 (PlanLimitService), TASK-034 (NotificationService)
