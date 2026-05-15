---
id: TASK-027
title: Página de Configurações do Usuário
status: done
agent: fullstack
priority: medium
phase: 2
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-12
---

# TASK-027 — Página de Configurações do Usuário

**Tipo:** frontend + backend  
**Prioridade:** medium  
**Fase:** Phase 2  
**Dependências:** TASK-021 a 026 (CRM base)

---

## Objetivo

Criar uma página `/dashboard/settings` onde o usuário pode configurar preferências pessoais persistidas no servidor (banco de dados), em vez de apenas no localStorage.

---

## Escopo

### Preferências de interface
- **Tema** (Light / Dark / System) — sincronizar com o toggle do AppBar; persistir no perfil do usuário
- **Idioma** — mover o seletor de idioma da topbar para esta tela; aplicar ao perfil via API
- **Densidade** — Compact / Default (para tabelas e listas de CRM/ERP)

### Preferências de conta
- **Nome de exibição** — alterar o nome que aparece no avatar
- **Email** — exibição somente (com link para fluxo de alteração futuro)
- **Senha** — link para fluxo de reset de senha existente

### Notificações (fase futura)
- Alertas de plano (quota próxima do limite)
- Notificações de atividade (novos itens de CRM)

---

## Implementação esperada

### Frontend (Blazor)
- `Components/Pages/SettingsPage.razor` com `@page "/dashboard/settings"`
- Seções colapsáveis com `MudExpansionPanel`
- MudSwitch para tema, MudSelect para idioma, MudRadioGroup para densidade
- Botão Salvar por seção com feedback via `MudSnackbar`
- Link "Configurações" na NavMenu (abaixo de Security)

### Backend (API)
- `GET /api/account/preferences` — retorna preferências salvas
- `PATCH /api/account/preferences` — atualiza parcialmente
- Persistir em campo `Preferences` no documento do usuário no MongoDB

### Sincronização tema
- Ao carregar MainLayout, consultar preferência do servidor (ou manter localStorage como cache)
- Se servidor retornar `dark`, aplicar mesmo sem o toggle manual
- Toggle do AppBar continua funcionando imediatamente (localStorage) e sincroniza em background

---

## Critérios de aceite
- [x] Usuário abre `/dashboard/settings` e vê seções organizadas
- [x] Alterar tema na página reflete imediatamente no layout
- [x] Preferência persiste entre sessões (banco, não só localStorage)
- [x] Idioma alterado na settings recarrega a cultura sem sair da área autenticada
- [x] Link "Configurações" visível na sidebar
