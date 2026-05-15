---
id: TASK-074
title: Temas visuais (dark mode e tema customizado)
status: done
agent: frontend-dev
priority: medium
phase: 12
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Adicionar suporte a dark mode e temas customizados. O usuário escolhe o tema nas configurações e a preferência persiste.

## Frontend

- MudBlazor suporta dark mode nativamente via `MudThemeProvider IsDarkMode`
- Toggle dark/light em `SettingsPage.razor` (ou no menu de perfil no AppBar)
- Salvar preferência em localStorage via JS interop: `localStorage.setItem('triad_theme', 'dark'|'light')`
- Ler na inicialização em `MainLayout.razor`: `OnAfterRenderAsync` chama JS para ler localStorage e atualiza `IsDarkMode`
- Tema customizado: se Account tem `PrimaryColor` (do TASK-041 white-label), aplicar como `MudTheme.Palette.Primary` no `MudThemeProvider`
- `ThemeService` singleton para centralizar: `bool IsDarkMode`, `MudTheme CurrentTheme`, event `ThemeChanged`

## Critérios de aceite

- [ ] Toggle dark/light mode no AppBar (ícone lua/sol)
- [ ] Preferência persiste via localStorage
- [ ] Cor primária da conta aplicada no MudThemeProvider
- [ ] Transição suave entre temas
- [ ] Strings i18n desde o início

## Dependências

- TASK-041 (white-label PrimaryColor)
