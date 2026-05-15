---
id: TASK-123
title: Onboarding - salvar nome da empresa/workspace em Account.DisplayName (API + UI)
status: active
agent: fullstack
priority: high
phase: 19
created: 2026-05-14
updated: 2026-05-15
---

## Objetivo

Garantir que o campo "Nome da empresa/workspace" do onboarding persista no **Account** (tenant) e nao apenas no perfil do usuario.

Hoje existe persistencia de perfil do usuario (display name), mas nao ha um endpoint explicito e estavel para atualizar `Account.DisplayName` durante o onboarding.

## Criterios de aceite

- [ ] Backend: endpoint autenticado para atualizar `Account.DisplayName` do account atual (ex.: `PUT /api/account/display-name`)
- [ ] Validacoes basicas (nao vazio, tamanho max, sanitizacao)
- [ ] Autorizacao: apenas `TenantAdmin/Owner` do account pode atualizar
- [ ] Persistencia em `src/Triad.Io.Domain/Accounts/Account.cs` (`DisplayName`)
- [ ] Frontend: onboarding usa este endpoint ao concluir o passo do nome da empresa/workspace e so avanca quando persistir
- [ ] Erros exibidos com clareza no wizard
- [ ] Testes unitarios/API (minimo) para autorizacao e update

## Contexto

- Task relacionada: `knowledge/backlog/active/TASK-112-onboarding-settings-erro-persistencia.md`
- Entidade: `src/Triad.Io.Domain/Accounts/Account.cs`
- Onboarding UI: `src/Triad.Io.Web/Components/Shared/OnboardingWizard.razor`

## Log de implementacao

Owner: fullstack
Progress:
- API: `PUT /api/admin/tenant/display-name` (auth + TenantAdministrators) atualiza `Account.DisplayName` com validacoes.
- Web: `OnboardingWizard` agora usa `UpdateTenantDisplayNameAsync` no passo 1.

Next: adicionar teste de API para update + retornar ao settings/onboarding para consumir e exibir erros especificos.

## Revisao

