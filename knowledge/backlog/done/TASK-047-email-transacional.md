---
id: TASK-047
title: Notificações por e-mail transacional
status: done
agent: backend-dev
priority: high
phase: 7
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Enviar e-mails transacionais em eventos críticos: convite de usuário, boas-vindas ao registrar,
confirmação de pedido ERP, alerta de estoque baixo. Usa MailKit (SMTP) com templates Razor.

## Backend

### Dependência NuGet

```xml
<PackageReference Include="MailKit" Version="4.*" />
```

### Serviço `EmailService`

`src/Triad.Io.Api/Services/EmailService.cs`:

Interface `IEmailService`:
- `Task SendWelcomeAsync(string email, string name)`
- `Task SendInviteAsync(string email, string inviterName, string tenantName, string inviteUrl)`
- `Task SendOrderConfirmedAsync(string email, string orderNumber, decimal total, string currency)`
- `Task SendLowStockAlertAsync(string email, List<string> productNames)`

Implementação: MailKit `SmtpClient` com configuração de `appsettings.json`:
```json
"Smtp": {
  "Host": "localhost",
  "Port": 1025,
  "FromEmail": "noreply@triad.io",
  "FromName": "Triad.IO"
}
```

Usar Mailhog em desenvolvimento (já incluso no docker-compose via porta 1025/8025).

### Templates de e-mail

Templates HTML inline (sem Razor) em constantes estáticas no próprio serviço. Layout simples:
- Header com logo Triad.IO
- Corpo com a mensagem
- Footer com "Triad.IO — Todos os direitos reservados"

### Integração

- `TeamService.InviteAsync` → chamar `_emailService.SendInviteAsync` após criar o convite
- `AuthController POST /register` → `_emailService.SendWelcomeAsync` após criar conta
- `SalesOrderService.ConfirmAsync` → `_emailService.SendOrderConfirmedAsync` (fire-and-forget)
- `StockService.MoveStockAsync` → após baixar estoque, verificar se produto está abaixo de `MinStockAlert`; se sim, chamar `SendLowStockAlertAsync` (fire-and-forget)

### Configuração em Program.cs

```csharp
builder.Services.AddScoped<IEmailService, EmailService>();
```

## Critérios de aceite

- [ ] MailKit adicionado ao .csproj
- [ ] `IEmailService` com 4 métodos implementados
- [ ] Configuração SMTP lida de appsettings.json
- [ ] SendInviteAsync chamado em TeamService.InviteAsync
- [ ] SendWelcomeAsync chamado no registro
- [ ] SendOrderConfirmedAsync chamado em SalesOrderService.ConfirmAsync (fire-and-forget)
- [ ] SendLowStockAlertAsync chamado em StockService quando produto fica abaixo do mínimo
- [ ] docker-compose tem Mailhog para desenvolvimento (porta 1025 SMTP, 8025 UI)
- [ ] Sem falha silenciosa — erros de e-mail logados mas não propagados ao caller

## Dependências

- TASK-029 (TeamService.InviteAsync deve existir)
- TASK-037 (SalesOrderService.ConfirmAsync deve existir)
- TASK-033 (StockService.MoveStockAsync deve existir)
