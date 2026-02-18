# Item 2 Blueprint - Cadastro completo de conta com validação por e-mail

## Escopo

Fluxo de onboarding definido:

1. usuário preenche cadastro completo (PF ou PJ),
2. sistema mostra tela de sucesso e envia e-mail de boas-vindas com link,
3. usuário abre o link e informa código aleatório de uso único com validade,
4. usuário define senha e aceita termo de uso para efetivar o cadastro,
5. sistema faz login automático e redireciona para a home da aplicação.

## Campos obrigatórios no cadastro

- `documentType`: `CPF` ou `CNPJ`
- `documentNumber`: somente dígitos no backend
- `fullName`
- `phoneNumber`
- `email`

Regras de formatação no frontend:

- CPF com máscara `000.000.000-00`
- CNPJ com máscara `00.000.000/0000-00`
- ao trocar tipo de documento, a máscara deve ser reaplicada automaticamente
- enviar para API sempre sem máscara (somente números)

## Jornada de telas

### Tela 1 - Cadastro da conta

Entradas:

- tipo de documento (CPF/CNPJ),
- documento,
- nome completo,
- telefone,
- e-mail.

Saída esperada:

- mensagem de sucesso: e-mail enviado,
- navegação para tela de orientação de validação.

### Tela 2 - Sucesso do cadastro

Mensagem:

- "Enviamos um e-mail de boas-vindas para continuar seu cadastro."

Ações:

- aguardar abertura do link recebido no e-mail para continuar.

### Tela 3 - Validação e efetivação

Entradas:

- código recebido no e-mail (OTP),
- criação de senha (mínimo 8 caracteres),
- aceite do termo de uso (checkbox obrigatório).

Regras:

- código possui expiração (`expiresAtUtc`),
- código é de uso único (`consumedAtUtc` não nulo bloqueia reuso),
- máximo de tentativas por código para evitar brute force.

Saída:

- cadastro efetivado,
- login automático,
- redirecionamento para `/dashboard/home`.

Entrega de e-mail:

- envio via SMTP do Google (`smtp.gmail.com`, TLS, porta `587`).

## Estados do onboarding

- `PENDING_EMAIL_VERIFICATION`
- `PENDING_ACCOUNT_ACTIVATION`
- `ACTIVE_TRIAL`
- `TRIAL_EXPIRED`
- `ACTIVE_PAID`
- `SUSPENDED`

## Contrato de API (v1)

Base: `/api/onboarding`

### 1) Iniciar cadastro e disparar e-mail

`POST /api/onboarding/register/start`

Request:

```json
{
  "documentType": "CPF",
  "documentNumber": "12345678909",
  "fullName": "Ana Souza",
  "phoneNumber": "+5511999999999",
  "email": "ana@email.com"
}
```

Response `201`:

```json
{
  "registrationId": "REG_01J...",
  "status": "PENDING_EMAIL_VERIFICATION",
  "emailSent": true,
  "maskedEmail": "a***@email.com"
}
```

### 2) Reenviar e-mail de boas-vindas

`POST /api/onboarding/register/resend-email`

Request:

```json
{
  "registrationId": "REG_01J..."
}
```

Response `200`:

```json
{
  "emailSent": true
}
```

### 3) Efetivar cadastro (código + senha + termo)

`POST /api/onboarding/register/complete`

Request:

```json
{
  "registrationId": "REG_01J...",
  "code": "483912",
  "password": "StrongPass123!",
  "acceptTerms": true,
  "termVersion": "v1.0"
}
```

Response `200`:

```json
{
  "accessToken": "jwt...",
  "refreshToken": "rf_...",
  "tenantId": "TEN_01J...",
  "tenantPrefix": "TRD01",
  "status": "ACTIVE_TRIAL",
  "trialStartUtc": "2026-02-17T12:03:00Z",
  "trialEndUtc": "2026-03-19T12:03:00Z",
  "redirectTo": "/dashboard/home"
}
```

Erros esperados:

- `400` payload inválido, senha fraca ou termo não aceito
- `401` código inválido
- `410` código expirado
- `409` documento/e-mail já utilizados
- `429` excesso de tentativas

## Modelo MongoDB inicial

Coleções:

- `registration_requests`
- `email_verification_codes`
- `tenants`
- `accounts`
- `users`
- `term_versions`
- `term_acceptances`
- `subscriptions`
- `trial_controls`

### registration_requests

```json
{
  "_id": "REG_01J...",
  "documentType": "CPF",
  "documentNumber": "12345678909",
  "fullName": "Ana Souza",
  "phoneNumber": "+5511999999999",
  "email": "ana@email.com",
  "status": "PENDING_EMAIL_VERIFICATION",
  "createdAtUtc": "2026-02-17T11:58:00Z"
}
```

Índices:

- unique `{ "documentType": 1, "documentNumber": 1 }`
- unique `{ "email": 1 }`
- index `{ "status": 1, "createdAtUtc": 1 }`

### email_verification_codes

```json
{
  "_id": "EVC_01J...",
  "registrationId": "REG_01J...",
  "email": "ana@email.com",
  "codeHash": "hash...",
  "attempts": 0,
  "maxAttempts": 5,
  "expiresAtUtc": "2026-02-17T12:05:00Z",
  "consumedAtUtc": null
}
```

Índices:

- index `{ "registrationId": 1 }`
- index `{ "email": 1, "expiresAtUtc": 1 }`
- TTL `{ "expiresAtUtc": 1 }`

### tenants

```json
{
  "_id": "TEN_01J...",
  "prefix": "TRD01",
  "displayName": "Ana Souza",
  "status": "ACTIVE_TRIAL",
  "trialStartUtc": "2026-02-17T12:03:00Z",
  "trialEndUtc": "2026-03-19T12:03:00Z",
  "createdAtUtc": "2026-02-17T12:03:00Z"
}
```

Índices:

- unique `{ "prefix": 1 }`
- index `{ "status": 1, "trialEndUtc": 1 }`

### accounts

```json
{
  "_id": "ACC_01J...",
  "tenantId": "TEN_01J...",
  "tenantPrefix": "TRD01",
  "documentType": "CPF",
  "documentNumber": "12345678909",
  "fullName": "Ana Souza",
  "phoneNumber": "+5511999999999",
  "primaryEmail": "ana@email.com",
  "createdAtUtc": "2026-02-17T12:03:00Z"
}
```

Índices:

- unique `{ "tenantId": 1 }`
- unique `{ "documentType": 1, "documentNumber": 1 }`

### users

```json
{
  "_id": "USR_01J...",
  "tenantId": "TEN_01J...",
  "tenantPrefix": "TRD01",
  "email": "ana@email.com",
  "fullName": "Ana Souza",
  "passwordHash": "hash...",
  "role": "TenantAdmin",
  "isActive": true,
  "emailVerified": true
}
```

Índices:

- unique `{ "email": 1 }`
- index `{ "tenantId": 1, "role": 1 }`

### term_acceptances

```json
{
  "_id": "TAC_01J...",
  "tenantId": "TEN_01J...",
  "tenantPrefix": "TRD01",
  "termVersion": "v1.0",
  "acceptedByUserId": "USR_01J...",
  "acceptedAtUtc": "2026-02-17T12:03:00Z",
  "acceptedIp": "203.0.113.1",
  "acceptedUserAgent": "Mozilla/5.0"
}
```

Índices:

- unique `{ "tenantId": 1, "termVersion": 1 }`

## Regras críticas

- documento e e-mail não podem duplicar,
- código deve ser inválido após primeiro uso,
- senha só é criada na etapa final de efetivação,
- aceite de termo é obrigatório para concluir cadastro,
- após conclusão, emitir JWT e abrir sessão automaticamente,
- isolamento sempre por `tenantId` (prefixo é auxiliar, não segurança).
