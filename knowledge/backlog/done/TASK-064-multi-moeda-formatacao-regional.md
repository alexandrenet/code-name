---
id: TASK-064
title: Multi-moeda e formatação regional nos valores monetários
status: done
agent: backend-dev
priority: low
phase: 10
created: 2026-05-12
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Adicionar suporte a múltiplas moedas (BRL, USD, EUR) na conta do tenant. Valores monetários
em todo o sistema são formatados de acordo com a moeda da conta usando `IFormatProvider`.
Administradores podem alterar a moeda da conta via API.

## Backend

### Atualização na entidade `Account`

Adicionar campo em `Account` (ou entidade `TenantSettings` se existir):
```csharp
public string CurrencyCode { get; set; } = "BRL";  // ISO 4217
```

Migration não é necessária no MongoDB — o campo tem default e é adicionado ao salvar.

### Endpoint `PUT /api/account/currency`
- Requer `[Authorize(Roles = "Admin")]`
- Body: `{ "currencyCode": "USD" }`
- Valida que o código está em: `["BRL", "USD", "EUR"]`
- Persiste em `Account.CurrencyCode`
- Retorna 200 com o account atualizado

### Endpoint `GET /api/account/currency`
Retorna a moeda atual da conta:
```json
{ "currencyCode": "BRL", "symbol": "R$", "name": "Real Brasileiro" }
```

### Serviço `CurrencyFormatterService`

```csharp
public interface ICurrencyFormatterService
{
    string Format(decimal value, string currencyCode);
    CultureInfo GetCultureForCurrency(string currencyCode);
}
```

Mapeamento de cultura por moeda:
| CurrencyCode | CultureInfo |
|---|---|
| BRL | pt-BR |
| USD | en-US |
| EUR | de-DE |

Implementação usa `value.ToString("C", CultureInfo.GetCultureInfo(culture))`.
Registrar como `Singleton` no DI.

### Propagação para DTOs

Nos seguintes DTOs de resposta, incluir campo `*Formatted` além do `decimal`:
- `SalesOrderDto.TotalFormatted`
- `CrmDealDto.ValueFormatted`
- `ExecutiveSummaryDto.WonDealsValue30dFormatted`, `OrdersRevenue30dFormatted`

O controller deve resolver `CurrencyCode` do tenant (via claims ou `AccountService`) antes
de formatar.

## Critérios de aceite

- [x] Campo `CurrencyCode` em `Account` com default `"BRL"`
- [x] `PUT /api/account/currency` valida código e persiste (Admin only)
- [x] `GET /api/account/currency` retorna moeda atual com símbolo e nome
- [x] `CurrencyFormatterService` formata corretamente para BRL, USD e EUR
- [x] `SalesOrderDto`, `CrmDealDto` e `ExecutiveSummaryDto` incluem campos `*Formatted`
- [x] Códigos não suportados retornam 400 com lista de códigos aceitos
- [x] `CurrencyFormatterService` registrado como Singleton

## Dependências

- TASK-028 (CrmDeal), TASK-037 (SalesOrder), TASK-051 (ExecutiveSummaryDto)
