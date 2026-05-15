---
id: TASK-089
title: Página de perfil do usuário
status: done
agent: fullstack
priority: medium
phase: 16
created: 2026-05-13
updated: 2026-05-13
---

## Objetivo

Permitir que o usuário visualize e edite suas informações pessoais, troque de senha e gerencie preferências de idioma diretamente no dashboard.

## Frontend

### UserProfilePage.razor

- Rota: `/dashboard/profile`
- Seções:
  1. **Avatar** — `MudAvatar` com iniciais do DisplayName (sem upload de arquivo)
  2. **Nome de exibição** — campo editável com botão Salvar; chama `PUT /api/users/me/profile`
  3. **Email** — campo read-only (não editável)
  4. **Trocar senha** — formulário com Senha Atual, Nova Senha, Confirmar Nova Senha; chama `POST /api/users/me/change-password`
  5. **Status MFA** — exibe se ativo/inativo; link para página de segurança (`/dashboard/settings?tab=security`)
  6. **Idioma** — reutilizar componente `LanguageSelector` existente

### NavMenu / MainLayout

- Adicionar link "Perfil" no menu do avatar do usuário em `MainLayout.razor`

## Backend

### `PUT /api/users/me/profile`

- Body: `{ "displayName": "string" }`
- Atualiza `UserAccount.DisplayName` do usuário autenticado
- Retorna 200 com o perfil atualizado

### `POST /api/users/me/change-password`

- Body: `{ "currentPassword": "string", "newPassword": "string" }`
- Verifica hash da senha atual (BCrypt)
- Valida nova senha (mínimo 8 caracteres)
- Define novo hash e retorna 200
- Retorna 400 se senha atual incorreta ou nova senha inválida

## i18n

Adicionar nas três linguas (`SharedResource.resx`, `.es.resx`, `.pt-BR.resx`):

| Chave | pt-BR |
|---|---|
| Profile_Title | Meu Perfil |
| Profile_DisplayName | Nome de exibição |
| Profile_ChangePassword | Alterar senha |
| Profile_CurrentPassword | Senha atual |
| Profile_NewPassword | Nova senha |
| Profile_ConfirmPassword | Confirmar nova senha |
| Profile_PasswordMismatch | As senhas não coincidem |
| Profile_PasswordChanged | Senha alterada com sucesso |

## Critérios de aceite

- [x] `UserProfilePage.razor` acessível em `/dashboard/profile`
- [x] Avatar com iniciais renderiza corretamente
- [x] Edição de DisplayName persiste via API
- [x] Troca de senha valida senha atual e confirma nova
- [x] Erro exibido se senhas não coincidem
- [x] Link "Perfil" no menu do avatar em MainLayout
- [x] Todas as strings usam IStringLocalizer (sem hardcoded PT-BR)

## Dependências

- TASK-069 (2FA — link para página de segurança)
- TASK-063 (i18n Blazor — padrão de localização existente)

## Delegação

Delegado pelo @pm para @fullstack em 2026-05-13. Execução autônoma conforme knowledge/conventions/agents.md.
