---
id: TASK-076
title: Documentação API com Swagger/OpenAPI
status: done
agent: backend-dev
priority: medium
phase: 13
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Adicionar documentação interativa da API REST via Swagger UI. Toda a API deve estar documentada com descrições, exemplos e autenticação JWT configurada.

## Backend

- Instalar `Swashbuckle.AspNetCore` (ou usar o built-in do .NET 10 `Microsoft.AspNetCore.OpenApi`)
- Configurar em Program.cs: `builder.Services.AddOpenApi()` + `app.MapOpenApi()`
- Adicionar `SwaggerUI` em development: `app.UseSwaggerUI(c => c.SwaggerEndpoint("/openapi/v1.json", "Triad.Io API"))`
- Configurar JWT Bearer no Swagger: SecurityDefinition + SecurityRequirement
- Adicionar `[ProducesResponseType]` nos principais endpoints dos controllers
- XML comments em DTOs de request/response mais importantes
- Agrupar endpoints por tag (`[ApiExplorerSettings(GroupName = "crm")]`, etc.)
- Documentar: AuthController, CrmController, ErpController, AccountController

## Critérios de aceite

- [ ] `/swagger` abre Swagger UI em development
- [ ] JWT Bearer configurado no Swagger (pode autenticar e testar endpoints)
- [ ] Todos os controllers com pelo menos sumário XML
- [ ] Response types documentados nos principais endpoints
