---
id: TASK-088
title: Testes unitários para serviços core
status: done
agent: backend-dev
priority: medium
phase: 16
created: 2026-05-13
updated: 2026-05-13
---

## Objetivo

Adicionar suíte de testes unitários cobrindo os serviços core da API para garantir regressão segura em refatorações futuras.

## Implementação

### Projeto de testes

- Reaproveitado `src/Triad.Io.Api.Tests/Triad.Io.Api.Tests.csproj` (xUnit)
- Pacotes NuGet: `xunit`, `xunit.runner.visualstudio`, `Moq`, `FluentAssertions`, `Microsoft.NET.Test.Sdk`
- Referencia `Triad.Io.Api`

### Suítes de teste

**EmailTemplateServiceTests**
- Substituição de variáveis `{{variavel}}` com valores fornecidos
- Retorno do template padrão quando não há customização do tenant
- Retorno do template customizado quando existe para o tenant
- Upsert com `IsUpsert = true`

**PlanLimitServiceTests**
- Plano Basic respeita limite de contatos (ex: 500)
- Plano Pro permite contatos ilimitados
- `RequiresPlanAttribute` bloqueia acesso a feature não disponível no plano atual
- Limite de usuários por plano (Basic=3, Pro=10, Enterprise=ilimitado)

**JwtTokenServiceTests**
- Token gerado contém claims corretas (userId, tenantId, role)
- Token expirado é rejeitado na validação
- Claims são decodificadas corretamente do token válido
- `mfaToken` short-lived tem TTL diferente do token padrão

**InboundWebhookProcessorTests**
- Mapeamento de campo `nameField` → `Contact.Name`
- Mapeamento de campo `emailField` → `Contact.Email`
- Webhook inativo retorna sem criar contato
- Payload com campo ausente no mapeamento é ignorado (sem exception)

### Convenções

- Usar Moq para mockar `MongoContext` e dependências de infraestrutura
- Sem testes de integração (requerem container MongoDB — escopo futuro)
- Nomenclatura: `MethodName_Scenario_ExpectedResult`

## Critérios de aceite

- [x] Projeto de testes compila e integra ao `dotnet test`
- [x] Mínimo de 20 testes unitários passando
- [x] `EmailTemplateServiceTests` cobre substituição de variáveis, defaults e upsert
- [x] `PlanLimitServiceTests` cobre limites de plano Basic e Pro
- [x] `JwtTokenServiceTests` cobre geração e decodificação de claims
- [x] `InboundWebhookProcessorTests` cobre mapeamento de campos e webhook inativo
- [x] Zero dependência de MongoDB real (tudo mockado)

## Delegação

Delegado pelo @pm para @backend-dev em 2026-05-13. Execução autônoma conforme knowledge/conventions/agents.md.
