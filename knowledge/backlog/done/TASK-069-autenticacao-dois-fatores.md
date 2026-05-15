---
id: TASK-069
title: Two-Factor Authentication (2FA) via TOTP
status: done
agent: backend-dev
priority: high
phase: 11
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Adicionar suporte a TOTP (Google Authenticator / Authy) como segundo fator de autenticação.

## Backend

### Modelo

Adicionar a `UserAccount`:
- `TotpSecret string?` — segredo TOTP codificado em Base32 (nulo se 2FA inativo)
- `IsTotpEnabled bool` — flag de 2FA ativo

### Endpoints

**`POST /api/auth/totp/setup`** — Gera segredo TOTP
- Requer JWT válido (usuário autenticado)
- Gera segredo aleatório de 20 bytes via `OtpNet.KeyGeneration.GenerateRandomKey()`
- Retorna: `{ secretBase32, qrCodeUri, backupCodes[] }`
- `qrCodeUri` no formato `otpauth://totp/{issuer}:{email}?secret={base32}&issuer={issuer}`
- Gera 8 backup codes (UUID truncado 8 chars) — armazenar hashed em `UserAccount.BackupCodes`

**`POST /api/auth/totp/verify-setup`**
- Body: `{ code: "123456" }`
- Valida código TOTP com `OtpNet.Totp.VerifyTotp` (janela ±1)
- Se válido: seta `IsTotpEnabled = true`, persiste `TotpSecret`
- Retorna 200 OK ou 400 `{ "error": "invalid_code" }`

**`POST /api/auth/totp/disable`**
- Body: `{ password: "...", code: "123456" }`
- Valida senha + código TOTP
- Limpa `TotpSecret`, seta `IsTotpEnabled = false`

### Login flow com 2FA

Alterar `POST /api/auth/login`:
- Se credenciais válidas **e** `IsTotpEnabled == true`:
  - NÃO emite JWT completo
  - Emite `mfaToken` (JWT com claim `mfa_pending=true`, TTL 5 min, sem roles normais)
  - Retorna `{ requiresMfa: true, mfaToken: "..." }`

**`POST /api/auth/totp/validate`**
- Body: `{ mfaToken: "...", code: "123456" }`
- Valida `mfa_pending` claim no mfaToken
- Valida código TOTP
- Se válido: emite JWT completo com roles normais
- Aceita também backup codes (one-time use — invalidar após uso)

### Dependências NuGet

Adicionar `OtpNet` (NuGet) ao projeto `Triad.Io.Api`.

## Frontend

### Aba "Segurança" em SettingsPage.razor

Nova aba `MudTab` "Segurança" em `SettingsPage.razor`:
- Se 2FA inativo: botão "Ativar autenticação de dois fatores"
  - Ao clicar: POST /api/auth/totp/setup → abre `MudDialog` com:
    - `MudImage` exibindo QR code (data URI gerado via `QRCoder` ou link de imagem do Google Charts)
    - Campo `MudTextField` para digitar código TOTP de confirmação
    - Botão "Confirmar" → POST /api/auth/totp/verify-setup
    - Exibe backup codes após confirmação bem-sucedida
- Se 2FA ativo: badge "Ativo" + botão "Desativar"
  - Dialog de desativação pede senha + código TOTP

### Login page

Em `LoginPage.razor` (ou equivalente):
- Após submit das credenciais, se response contém `requiresMfa: true`:
  - Exibe segundo step: campo para código TOTP (6 dígitos) + link "Usar backup code"
  - POST /api/auth/totp/validate com mfaToken + code

## Critérios de aceite

- [ ] TOTP setup/verify/disable endpoints funcionais
- [ ] Login com 2FA retorna `requiresMfa: true` + `mfaToken`
- [ ] POST /api/auth/totp/validate emite JWT completo após código válido
- [ ] QR code exibido corretamente na aba Segurança do Settings
- [ ] 8 backup codes gerados no setup e invalidados após uso
- [ ] OtpNet instalado e em uso para geração e verificação

## Dependências

- TASK-039 (JwtTokenService deve existir)
- TASK-027 (SettingsPage.razor deve existir)
