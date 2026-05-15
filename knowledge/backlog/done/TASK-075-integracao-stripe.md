---
id: TASK-075
title: Integração com Stripe para assinaturas
status: done
agent: backend-dev
priority: high
phase: 13
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Integrar Stripe para processamento real de pagamentos de assinatura. Permitir upgrade de plano com cobrança automática.

## Backend

- Instalar `Stripe.net` NuGet
- `StripeOptions` em appsettings: `SecretKey`, `PublishableKey`, `WebhookSecret`
- `StripeService` com métodos:
  - `CreateCheckoutSessionAsync(accountId, planCode)` — cria Stripe Checkout Session para o plano solicitado, retorna sessionUrl
  - `HandleWebhookAsync(payload, signature)` — processa eventos Stripe: `checkout.session.completed` → atualiza Account.Subscription.PlanCode; `invoice.payment_failed` → notifica admin
- `POST /api/billing/checkout` — [Authorize(Roles="Admin")] — cria sessão e retorna `{ checkoutUrl }`
- `POST /api/billing/webhook` — [AllowAnonymous] — endpoint para Stripe chamar, valida assinatura HMAC
- `GET /api/billing/portal` — [Authorize(Roles="Admin")] — cria Stripe Customer Portal session para gerenciar assinatura
- Preços hardcoded por planCode (em appsettings): Pro=199BRL, Enterprise=999BRL

## Frontend

- Em `SubscriptionPage.razor`, substituir "Solicitar upgrade" por botão "Assinar agora" que chama `POST /api/billing/checkout` e redireciona para Stripe Checkout (window.location.href via JSInterop)
- Botão "Gerenciar assinatura" que abre o Stripe Portal

## Critérios de aceite

- [ ] Stripe Checkout Session criada com sucesso
- [ ] Webhook valida assinatura e atualiza plano
- [ ] Botão "Assinar agora" na SubscriptionPage
- [ ] Stripe Portal acessível para gerenciar assinatura

## Dependências

- TASK-055 (SubscriptionPage)
