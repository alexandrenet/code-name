---
id: TASK-070
title: Onboarding wizard para novos tenants
status: done
agent: fullstack
priority: high
phase: 11
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Guia de onboarding passo a passo para novos usuários após o primeiro login. Aparece uma vez e não volta.

## Backend

### Modelo

Adicionar a `UserAccount`:
- `OnboardingCompleted bool` — default `false`

### Endpoints

**`POST /api/account/onboarding/complete`**
- Requer JWT válido
- Seta `OnboardingCompleted = true` para o usuário autenticado
- Retorna 200 OK

**`GET /api/account/profile`** (já existente)
- Garantir que retorna `onboardingCompleted` no DTO

## Frontend

### `OnboardingWizard.razor`
`src/Triad.Io.Web/Components/Shared/OnboardingWizard.razor`

Componente `MudDialog` fullscreen com `MudStepper` de 4 steps:

**Step 1 — "Bem-vindo! Como se chama sua empresa?"**
- Campo `MudTextField` para `DisplayName` do tenant
- Salva via `PUT /api/account/profile` ao avançar

**Step 2 — "Adicione seu primeiro contato"**
- Formulário simplificado: Nome, Email, Empresa (campos opcionais exceto Nome)
- Submete via `POST /api/crm/contacts` ao avançar
- Botão "Pular" disponível

**Step 3 — "Convide um colega"**
- Campo de email
- Submete via `POST /api/account/team/invite` ao avançar
- Botão "Pular" disponível

**Step 4 — "Tudo pronto!"**
- Checklist estático do que o usuário pode fazer (CRM, ERP, Dashboard, etc.)
- Botão "Começar" — finaliza wizard

### Navegação

- Botões "Anterior" / "Próximo" em todos os steps (exceto Step 1 sem Anterior, Step 4 sem Próximo)
- Steps 2 e 3 têm botão "Pular" que avança sem executar a ação
- Ao clicar "Começar" (Step 4): POST /api/account/onboarding/complete → fecha dialog

### Exibição automática

Em `MainLayout.razor`:
- Após autenticação bem-sucedida, verificar `OnboardingCompleted` no perfil do usuário
- Se `false`: renderizar `<OnboardingWizard />` com `IsVisible="true"`
- State management: propriedade `_showOnboarding` controlada por `OnInitializedAsync`

## Critérios de aceite

- [ ] `OnboardingCompleted` adicionado a `UserAccount`
- [ ] `POST /api/account/onboarding/complete` funciona e persiste flag
- [ ] GET do perfil retorna `onboardingCompleted`
- [ ] Wizard aparece automaticamente no primeiro login (`OnboardingCompleted == false`)
- [ ] 4 steps com navegação Anterior/Próximo
- [ ] Steps 2 e 3 têm Skip disponível sem executar ação
- [ ] Ao concluir ou pular tudo, POST /complete é chamado e wizard não reaparece
- [ ] Strings i18n desde o início (usar `IStringLocalizer`)

## Dependências

- TASK-021 (CrmContactService/endpoint), TASK-029 (InviteUser endpoint)
- TASK-063 (i18n infrastructure)
