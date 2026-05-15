---
id: TASK-029
title: Convite de usuários e gestão de equipe
status: done
agent: fullstack
priority: high
phase: 3
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Implementar o fluxo completo de convite de novos membros para um tenant, com gestão da equipe na UI Blazor e enforcement do limite de usuários por plano (Basic: máximo 3).

## Backend

### Entidade `UserInvitation` (`src/Triad.Io.Domain/Account/UserInvitation.cs`)

```
Id              string (GUID)
AccountId       string
TenantPrefix    string
InviteeEmail    string
Role            string  ("Admin" | "User")
Token           string (GUID, gerado no servidor)
ExpiresAtUtc    DateTime  (now + 48h)
AcceptedAt      DateTime?
CreatedAtUtc    DateTime
```

Coleção MongoDB: `user_invitations`
Indexes: `(AccountId, TenantPrefix)`, `(Token)` unique

### Endpoints

**POST /api/account/invite** (requer autenticação, role Admin)
- Valida limite de plano via `IPlanLimitService.CanAddUserAsync`
- Se limite atingido: retorna 402 com body padrão de `PlanLimitExceededException`
- Cria `UserInvitation` com token GUID e expiry de 48h
- Envia email via `IEmailSender` com link `{baseUrl}/Account/AcceptInvite?token={token}`
- Retorna 201 com `{ invitationId, inviteeEmail, expiresAt }`

**GET /api/account/invite/{token}/accept** (público, sem autenticação)
- Busca `UserInvitation` pelo token
- Valida: token existe, não expirado, não aceito ainda
- Cria `UserAccount` associado ao `AccountId` com o papel especificado
- Marca `AcceptedAt` no convite
- Redireciona para `/login` ou retorna 200 com instrução de login

**GET /api/account/team** (requer autenticação)
- Lista todos os `UserAccount` do mesmo `AccountId`
- Retorna: `[{ userId, name, email, role, joinedAt }]`
- Inclui contagem total e limite do plano: `{ users: [...], count: 2, maxAllowed: 3, planName: "Basic" }`

**DELETE /api/account/team/{userId}** (requer autenticação, role Admin)
- Remove usuário do tenant (soft delete ou remoção do `UserAccount`)
- Não permite remover o último Admin
- Retorna 204 ou 400 com `{ "error": "cannot_remove_last_admin" }`

### Envio de email

Usar `IEmailSender` já registrado no DI (ou criar stub se não existir):
- Assunto: "Você foi convidado para {TenantName} no Triad.IO"
- Corpo: link de aceitação com validade de 48h

## Frontend

### `TeamPage.razor`

Arquivo: `src/Triad.Io.Web/Components/Pages/TeamPage.razor`
Rota: `@page "/dashboard/team"`

Layout:
- Header: "Equipe" com contagem atual vs limite (`MudText`: "2 de 3 usuários — Plano Basic")
- `MudSimpleTable` com colunas: Nome, Email, Papel, Entrou em, Ações
- Coluna Ações: botão "Remover" (MudIconButton, desabilitado para si mesmo e para último Admin)
- Botão "Convidar usuário" (MudButton) no topo da página

### `MudDialog` — Convidar Usuário

Campos:
- Email (MudTextField type="email", required)
- Papel (MudSelect: "Admin" / "Usuário")

Ao confirmar:
- Chama `POST /api/account/invite`
- Sucesso: fecha dialog + MudSnackbar "Convite enviado para {email}"
- Erro 402: exibe MudAlert de upgrade dentro do dialog

### Prompt de upgrade (Basic no limite)

Quando `count >= maxAllowed`:
```razor
<MudAlert Severity="Severity.Warning">
    Você atingiu o limite de 3 usuários do plano Basic.
    <MudButton Href="/dashboard/subscription">Fazer upgrade para Pro</MudButton>
</MudAlert>
```

O botão "Convidar usuário" deve ser desabilitado quando no limite.

### NavMenu

Adicionar link "Equipe" abaixo de "Security":
```razor
<MudNavLink Href="/dashboard/team" Icon="@Icons.Material.Filled.Group">Equipe</MudNavLink>
```

## Critérios de aceite

- [ ] Entidade `UserInvitation` criada e coleção `user_invitations` no MongoDB
- [ ] `POST /api/account/invite` cria convite e envia email
- [ ] Limite de 3 usuários enforçado para Basic via `PlanLimitService`
- [ ] `GET /api/account/invite/{token}/accept` valida token e cria `UserAccount`
- [ ] `GET /api/account/team` retorna lista com metadados de limite
- [ ] `DELETE /api/account/team/{userId}` protege contra remoção do último Admin
- [ ] `TeamPage.razor` exibe tabela com todos os membros da equipe
- [ ] Dialog de convite envia o form e exibe feedback correto
- [ ] MudAlert de upgrade exibido quando no limite
- [ ] Link "Equipe" visível na NavMenu

## Dependências

- TASK-025 (`IPlanLimitService.CanAddUserAsync` já implementado)
- `IEmailSender` deve estar registrado no DI (verificar/criar stub se necessário)
