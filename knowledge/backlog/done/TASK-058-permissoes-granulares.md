---
id: TASK-058
title: Permissões granulares por recurso (RBAC extenso)
status: done
agent: backend-dev
priority: medium
phase: 9
created: 2026-05-12
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Expandir o sistema de roles (Admin/Member) com permissões granulares por módulo:
CRM read-only, ERP view-only, Reports blocked. Persistido por usuário, verificado no middleware.

## Backend

### Entidade `UserPermissions` (novo campo em UserAccount)

Adicionar a `UserAccount`:
```csharp
public UserPermissions Permissions { get; set; } = UserPermissions.Default;
```

```csharp
public sealed class UserPermissions
{
    public bool CrmRead { get; set; } = true;
    public bool CrmWrite { get; set; } = true;
    public bool ErpRead { get; set; } = true;
    public bool ErpWrite { get; set; } = true;
    public bool ReportsAccess { get; set; } = true;
    public bool TeamManagement { get; set; } = false;

    public static UserPermissions Default => new();
    public static UserPermissions AdminDefault => new() { TeamManagement = true };
}
```

### Endpoint `PUT /api/account/team/{userId}/permissions`

Requer `[Authorize(Roles = "Admin")]`. Atualiza `UserPermissions` no usuário especificado.

### Policy checks

Criar `PermissionRequirement` + `PermissionAuthorizationHandler`:
- `[RequirePermission("CrmWrite")]` → bloqueia POST/PUT/DELETE em CrmController se CrmWrite=false
- Retorna 403 `{ "error": "permission_denied", "permission": "CrmWrite" }`

Registrar no DI em Program.cs.

## Frontend

### Edição de permissões em `TeamPage.razor`

Adicionar botão "Permissões" em cada membro da equipe (somente Admin):
- Abre `MudDialog` com toggles `MudSwitch` para cada permissão
- Salva via `PUT /api/account/team/{userId}/permissions`

## Critérios de aceite
- [ ] `UserPermissions` adicionado a `UserAccount`
- [ ] `PUT /api/account/team/{userId}/permissions` funciona (Admin only)
- [ ] `PermissionAuthorizationHandler` registrado
- [ ] Dialog de edição de permissões em TeamPage.razor
- [ ] 403 com message descritiva para permissão negada

## Dependências
- TASK-029 (TeamPage.razor deve existir)
