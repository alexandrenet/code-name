---
id: TASK-072
title: SSO com Google OAuth
status: done
agent: fullstack
priority: medium
phase: 12
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Permitir login e registro via conta Google (OAuth 2.0 / OIDC). Alternativa ao login por email/senha.

## Backend

- Instalar `Microsoft.AspNetCore.Authentication.Google` (NuGet)
- Configurar `AddGoogle(opts => { opts.ClientId = ...; opts.ClientSecret = ...; })` em Program.cs — ler de appsettings
- `GET /api/auth/google` — redireciona para Google consent screen
- `GET /api/auth/google/callback` — recebe code, troca por token, extrai email/nome do Google profile
- Se email já existe em users: faz login (gera JWT)
- Se email não existe: cria UserAccount com `PasswordHash = ""`, `AuthProvider = "google"`, gera JWT
- `AuthProvider` string adicionado ao UserAccount

## Frontend

- Botão "Entrar com Google" na página de login (MudButton com ícone Google)
- Redireciona para `GET /api/auth/google`
- Callback handling: quando retorna com token, armazenar na sessão igual ao login normal

## Critérios de aceite

- [ ] Fluxo completo Google OAuth funcional
- [ ] Usuário Google existente faz login sem senha
- [ ] Novo usuário Google tem conta criada automaticamente
- [ ] Botão Google na tela de login

## Dependências

Requer ClientId e ClientSecret do Google Cloud Console (configurar em appsettings)
