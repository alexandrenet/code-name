---
id: TASK-049
title: Testes de integração da API (xUnit + Testcontainers)
status: done
agent: backend-dev
priority: high
phase: 7
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Criar projeto de testes de integração para o `Triad.Io.Api` usando xUnit e Testcontainers
para MongoDB. Cobrir fluxos críticos: autenticação, CRUD de contatos, pedidos ERP e rate limiting.

## Backend

### Projeto de testes

Criar `src/Triad.Io.Api.Tests/Triad.Io.Api.Tests.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="10.*" />
    <PackageReference Include="Testcontainers.MongoDb" Version="4.*" />
    <PackageReference Include="xunit" Version="2.*" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.*" />
    <PackageReference Include="FluentAssertions" Version="7.*" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="../Triad.Io.Api/Triad.Io.Api.csproj" />
  </ItemGroup>
</Project>
```

### `ApiTestFixture`

`src/Triad.Io.Api.Tests/ApiTestFixture.cs`:
- Sobe container MongoDB via Testcontainers
- Cria `WebApplicationFactory<Program>` sobrescrevendo MongoDB connection string
- Expõe `HttpClient` autenticado (cria tenant + user, faz login, injeta Bearer token)
- `IAsyncLifetime` — container sobe uma vez por suite, derruba no `DisposeAsync`

### Suites de teste

**`AuthTests.cs`** (5 testes):
- Login com credenciais válidas → 200 + tokens
- Login com senha errada → 401
- Refresh com token válido → 200 + novos tokens
- Refresh com token inválido → 401
- Logout → 204; refresh posterior → 401

**`CrmContactTests.cs`** (6 testes):
- Criar contato → 201 + Location header
- Listar contatos → 200 com paginação
- Buscar contato por ID → 200
- Buscar ID inexistente → 404
- Atualizar contato → 200
- Deletar contato → 204; GET posterior → 404

**`ErpOrderTests.cs`** (5 testes):
- Criar pedido em Draft → 201
- Confirmar pedido com estoque suficiente → 200 (status = Confirmed)
- Confirmar sem estoque → 400 com detalhes por produto
- Ciclo completo Draft→Confirmed→Shipped→Delivered → 200 em cada etapa
- Cancelar Confirmed → estoque estornado

**`RateLimitTests.cs`** (2 testes):
- Chamar /api/auth/login 11 vezes seguidas → 11ª retorna 429
- Header Retry-After presente no 429

## Critérios de aceite

- [ ] Projeto `Triad.Io.Api.Tests` criado e referenciado na solution
- [ ] Testcontainers MongoDB sobe e desce corretamente
- [ ] `ApiTestFixture` cria usuário/tenant e autentica automaticamente
- [ ] Todos os 18 testes passam em `dotnet test`
- [ ] Nenhum teste usa mocks de banco — tudo com container real
- [ ] `RateLimitTests` verifica header Retry-After

## Dependências

- TASK-039 (refresh token)
- TASK-043 (rate limiting)
- TASK-037 (ERP orders)
