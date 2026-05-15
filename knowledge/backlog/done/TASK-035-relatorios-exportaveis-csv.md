---
id: TASK-035
title: Relatórios exportáveis (CSV/Excel)
status: done
agent: backend-dev
priority: medium
phase: 4
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Adicionar exportação de dados do CRM em formato CSV. Usuários do plano Pro ou Enterprise podem baixar todos os contatos e empresas do seu tenant como arquivo CSV. Plano Basic recebe 403 com mensagem de upgrade. A geração usa streaming para evitar carregamento de toda a coleção em memória.

## Backend

### Dependência NuGet

Adicionar ao `src/Triad.Io.Api/Triad.Io.Api.csproj`:

```xml
<PackageReference Include="CsvHelper" Version="33.*" />
```

### Endpoints

Adicionar ao `CrmController`:

```
GET /api/crm/contacts/export?format=csv     → CSV stream / 403
GET /api/crm/companies/export?format=csv    → CSV stream / 403
```

Ambos protegidos com `[RequiresPlan("pro")]` — retornar 403 com body `{ "error": "Export disponível apenas no plano Pro ou superior." }` para usuários Basic.

### Resposta HTTP

- `Content-Type: text/csv; charset=utf-8`
- `Content-Disposition: attachment; filename="contacts-{yyyy-MM-dd}.csv"` (ou `companies-...`)
- Streaming via `StreamWriter` + `CsvWriter` do CsvHelper — não bufferizar todos os registros

### Colunas — contacts export

| Coluna | Campo |
|--------|-------|
| Name | `Name` |
| Email | `Email` |
| Phone | `Phone` |
| CompanyName | `CompanyName` (desnormalizado ou lookup) |
| Tags | Tags unidas por vírgula |
| Notes | `Notes` |
| CreatedAt | `CreatedAtUtc` em ISO 8601 |

### Colunas — companies export

| Coluna | Campo |
|--------|-------|
| Name | `Name` |
| VatNumber | `VatNumber` |
| Website | `Website` |
| Phone | `Phone` |
| Email | `Email` |
| Tags | Tags unidas por vírgula |
| Notes | `Notes` |
| CreatedAt | `CreatedAtUtc` em ISO 8601 |

### Implementação do serviço

Criar método `ExportContactsCsvAsync(tenantContext, Stream outputStream)` e `ExportCompaniesCsvAsync` em `CrmService` (ou classe dedicada `CrmExportService`). O controller passa `Response.Body` como stream, define os headers antes de iniciar a escrita, e usa `await foreach` sobre cursor MongoDB para processar em lote.

## Frontend (mudança mínima)

Adicionar botão de exportação nas páginas `ContactsPage.razor` e `CompaniesPage.razor` (TASK-023). Implementação via link direto — sem chamada ao ApiGateway:

```razor
<MudTooltip Text="Exportar CSV">
    <MudIconButton Icon="@Icons.Material.Filled.Download"
                   Href="/api/crm/contacts/export?format=csv"
                   download="contacts.csv" />
</MudTooltip>
```

O atributo `download` no elemento âncora gerado pelo MudIconButton dispara o download diretamente pelo browser, passando o cookie de autenticação (ou adicionar token via query param se necessário conforme auth do projeto).

## Critérios de aceite

- [ ] `CsvHelper` adicionado ao `.csproj`
- [ ] `GET /api/crm/contacts/export?format=csv` retorna CSV com colunas corretas
- [ ] `GET /api/crm/companies/export?format=csv` retorna CSV com colunas corretas
- [ ] Headers `Content-Type` e `Content-Disposition` corretos com data no filename
- [ ] `[RequiresPlan("pro")]` bloqueia Basic com 403 e mensagem clara
- [ ] Exportação usa streaming — sem carregar toda a coleção em memória de uma vez
- [ ] Tags exportadas como string delimitada por vírgula em campo único
- [ ] Botão de download visível em `ContactsPage.razor` e `CompaniesPage.razor`
- [ ] Todos os registros do tenant são exportados (sem limite de paginação)

## Dependências

- TASK-021 (CRUD de contatos e empresas deve existir)
- TASK-023 (páginas Blazor para adicionar botão de download)
- `knowledge/conventions/backend.md`
