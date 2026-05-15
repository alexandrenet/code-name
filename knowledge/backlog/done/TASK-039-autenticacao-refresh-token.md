---
id: TASK-039
title: Autenticação — refresh token e sessão persistente
status: done
agent: backend-dev
priority: high
phase: 5
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Implementar refresh token para manter sessões ativas sem forçar novo login. O access token JWT passa a ter TTL curto (15 min); o refresh token (30 dias) é armazenado na entidade `UserAccount` e renovado a cada uso. O frontend em `ApiGateway.cs` intercepta respostas 401 e faz refresh automático antes de repetir a requisição original.

## Backend

### Alterações na entidade `UserAccount`

Adicionar campos em `src/Triad.Io.Domain/Account/UserAccount.cs`:
```
RefreshToken            string?     ← GUID gerado no login; null após logout
RefreshTokenExpiresAt   DateTime?   ← now + 30 dias
```

### Alterações no login (`POST /api/auth/login`)

Em `JwtTokenService` ou `AuthController`:
- Reduzir TTL do access token JWT para **15 minutos**
- Na resposta de login bem-sucedido: gerar refresh token (novo GUID), salvar em `UserAccount.RefreshToken` e `RefreshTokenExpiresAt = now + 30d`
- Retornar `LoginResponse` expandido:

```csharp
public class LoginResponse
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public DateTime AccessTokenExpiresAt { get; set; }
    public DateTime RefreshTokenExpiresAt { get; set; }
    // demais campos existentes preservados
}
```

### Endpoint `POST /api/auth/refresh` (público, sem `[Authorize]`)

Body:
```json
{ "refreshToken": "guid-aqui" }
```

Lógica:
1. Buscar `UserAccount` pelo `RefreshToken`
2. Validar: token existe, `RefreshTokenExpiresAt > now`, `UserAccount` ativo
3. Gerar novo JWT access token (15 min)
4. Gerar novo refresh token (GUID), atualizar `UserAccount.RefreshToken` e `RefreshTokenExpiresAt`
5. Retornar o mesmo shape de `LoginResponse`
6. Em falha de validação: retornar 401 com `{ "error": "invalid_refresh_token" }`

### Endpoint `POST /api/auth/logout` (requer `[Authorize]`)

Lógica:
- Extrair `UserId` de `HttpContext.User.Claims`
- Definir `UserAccount.RefreshToken = null` e `RefreshTokenExpiresAt = null`
- Retornar 204 No Content

### Index MongoDB

Adicionar index em `user_accounts` para buscas por refresh token:
- Index: `(RefreshToken)` — sparse (somente documentos com campo não-nulo)

## Frontend

### `ApiGateway.cs` — interceptação de 401

Arquivo: `src/Triad.Io.Web/Services/ApiGateway.cs`

Implementar lógica de retry automático com refresh:
1. Armazenar `refreshToken` em `HttpContext.Session` junto com `accessToken` no momento do login
2. Em todas as chamadas autenticadas, ao receber resposta HTTP 401:
   a. Verificar se há `refreshToken` na sessão
   b. Chamar `POST /api/auth/refresh` com o refresh token armazenado
   c. Se refresh bem-sucedido: atualizar `accessToken` e `refreshToken` na sessão, repetir a requisição original com o novo access token
   d. Se refresh falhar (401): limpar sessão e redirecionar para `/login`
3. Evitar loop infinito: não fazer retry no próprio endpoint `/api/auth/refresh`

### Logout

No método de logout do `ApiGateway` (ou `AuthService`):
- Chamar `POST /api/auth/logout` com o access token atual
- Limpar `accessToken` e `refreshToken` da sessão
- Redirecionar para `/login`

## Critérios de aceite

- [x] Campos `RefreshToken` e `RefreshTokenExpiresAt` adicionados a `UserAccount`
- [x] TTL do access token JWT reduzido para 15 minutos
- [x] Login retorna `refreshToken` no `LoginResponse`
- [x] `POST /api/auth/refresh` valida token, renova ambos e retorna novo `LoginResponse`
- [x] Refresh token com rotação: cada uso gera um novo token (o anterior é invalidado)
- [x] `POST /api/auth/logout` invalida o refresh token no banco
- [x] `POST /api/auth/refresh` retorna 401 para token inválido ou expirado
- [x] Index sparse criado em `user_accounts.RefreshToken`
- [x] `ApiGateway.cs` intercepta 401 e faz refresh automático antes de repetir a requisição
- [x] Após refresh bem-sucedido, novos tokens são salvos na sessão
- [x] Falha no refresh redireciona para `/login` sem loop infinito
- [x] Logout limpa ambos os tokens da sessão e invalida no backend

## Dependências

- `JwtTokenService` em `src/Triad.Io.Api/Security/JwtTokenService.cs` (já existe)
- `UserAccount` em `src/Triad.Io.Domain/Account/` (já existe)
- `ApiGateway` em `src/Triad.Io.Web/Services/ApiGateway.cs` (já existe)
