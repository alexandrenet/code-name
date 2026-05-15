---
id: TASK-052
title: Relatório de produtividade da equipe
status: done
agent: fullstack
priority: medium
phase: 8
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Exibir um painel de produtividade por membro da equipe: quantas atividades criou, quantas concluiu,
deals ganhos e tarefas pendentes. Disponível para Admin e acima.

## Backend

### Endpoint `GET /api/reports/team-productivity`
Requer `[Authorize(Roles = "Admin")]`.

Agrega por `CreatedByUserId` em `crm_activities`:
- Total de atividades criadas
- Atividades concluídas (Status=Completed)
- Tarefas pendentes (Type=Task, Status=Pending)

Faz lookup de nome do usuário em `user_accounts`.

Retorna lista de `TeamMemberProductivityDto`:
```csharp
public record TeamMemberProductivityDto(
    string UserId,
    string FullName,
    int TotalActivities,
    int CompletedActivities,
    int PendingTasks);
```

Criar `ReportsController` com este endpoint.

## Frontend

### `TeamProductivityPage.razor`
`@page "/dashboard/reports/team"`

**Layout:**
- Título "Produtividade da Equipe"
- MudDataGrid com colunas: Nome, Atividades Totais, Concluídas, Pendentes, Taxa de Conclusão (%)
- Taxa de conclusão: `MudProgressLinear` inline
- Filtro de período (últimos 30 dias, 90 dias, todo o tempo) — passado como query param

### NavMenu
Novo grupo "Relatórios" (ou link direto) abaixo do grupo ERP:
```razor
<MudNavLink Href="/dashboard/reports/team" Icon="@Icons.Material.Filled.Assessment">Equipe</MudNavLink>
```

## Critérios de aceite
- [ ] `GET /api/reports/team-productivity` retorna dados por membro
- [ ] Apenas Admin pode acessar (401/403 para outros)
- [ ] TeamProductivityPage.razor com MudDataGrid
- [ ] Taxa de conclusão em MudProgressLinear
- [ ] Filtro de período funcional

## Dependências
- TASK-022 (crm_activities), TASK-029 (user_accounts/team)
