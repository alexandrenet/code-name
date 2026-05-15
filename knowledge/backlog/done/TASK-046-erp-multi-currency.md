---
id: TASK-046
title: ERP — Suporte a múltiplas moedas com taxa de câmbio
status: done
agent: fullstack
priority: low
phase: 7
created: 2026-05-12
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Permitir que pedidos de venda sejam criados em BRL, USD ou EUR. Armazenar a taxa de câmbio
no momento da criação e converter automaticamente para a moeda base do tenant na exibição consolidada.

## Backend

### Entidade `ExchangeRate` (novo, src/Triad.Io.Domain/Erp/)

```
Id              string (GUID)
BaseCurrency    string   ← "BRL"
QuoteCurrency   string   ← "USD" | "EUR"
Rate            decimal
ValidAt         DateTime ← timestamp da cotação
```

### Endpoint público (sem auth)

`GET /api/erp/exchange-rates?base=BRL` — retorna taxas atuais. No MVP: taxas fixas
configuradas em `appsettings.json` (sem integração com API de câmbio externa).

### SalesOrder — campos adicionais

- `ExchangeRateToBase decimal` — taxa no momento da criação
- `TotalInBaseCurrency decimal` — computed: Total * ExchangeRateToBase

### ErpDashboardService — RevenueThisMonth

Somar `TotalInBaseCurrency` em vez de `Total` para unificar moedas no dashboard.

## Frontend

### OrderDialog.razor

- Ao selecionar Currency != "BRL": buscar taxa atual e exibir abaixo do campo:
  "Taxa atual: 1 USD = 5.25 BRL"
- Exibir Total e TotalInBaseCurrency no rodapé do dialog

### OrdersPage.razor — coluna Total

Exibir como `{Total} {Currency}` (ex: "1000 USD") com tooltip mostrando equivalente em BRL.

## Critérios de aceite

- [ ] Entidade ExchangeRate criada
- [ ] GET /api/erp/exchange-rates retorna taxas configuradas
- [ ] SalesOrder armazena taxa e total convertido na criação
- [ ] Dashboard soma TotalInBaseCurrency
- [ ] OrderDialog exibe taxa e total convertido em tempo real
- [ ] OrdersPage exibe moeda ao lado do valor

## Dependências

- TASK-037 (SalesOrder deve existir)
- TASK-038 (ErpDashboardService deve existir)
