---
id: TASK-023
title: CRM — Páginas Blazor para Contatos e Empresas (frontend)
status: done
agent: frontend-dev
priority: high
created: 2026-05-13
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Criar as páginas Razor do Blazor Server e os métodos no `ApiGateway` necessários para que o usuário liste, crie, edite e exclua contatos e empresas no dashboard. A UI usa MudBlazor e se comunica com a API via `ApiGateway` injetado. Operações de escrita (criar, editar, excluir) são feitas via `MudDialog` inline, sem navegação para página separada.

## Contexto técnico

### Arquitetura do frontend

O dashboard usa Blazor Server com MudBlazor 9.4.0. Não existem MVC Razor Views nem controllers Web para rotas `/dashboard/*`. Novas páginas são Razor components com diretiva `@page`. O padrão de referência é `src/Triad.Io.Web/Components/Pages/ChatPage.razor`.

### Estrutura de arquivos a criar

```
src/Triad.Io.Web/
  Components/Pages/Crm/
    ContactsPage.razor       ← @page "/dashboard/crm/contacts"
    CompaniesPage.razor      ← @page "/dashboard/crm/companies"
```

### ContactsPage.razor — `@page "/dashboard/crm/contacts"`

**Injeções necessárias:**
```razor
@inject AppAuthState Auth
@inject ApiGateway Api
@inject IDialogService DialogService
@inject ISnackbar Snackbar
```

**Layout da página:**
- `MudText Typo="Typo.h5"` com o título "Contatos" e um `MudButton` "Novo Contato" alinhado à direita (usar `MudStack Row="true" Justify="Justify.SpaceBetween"`)
- Banner de limite Basic: `MudAlert` com `Severity.Warning` visível quando `contactLimitPercent >= 80` no plano Basic; `Severity.Error` com botão "Fazer upgrade" quando 100%
- `MudTextField` de busca com debounce de 400 ms filtrando por nome/email
- `MudDataGrid` com as colunas: Nome, Email, Telefone, Empresa, Tags, Ações

**MudDataGrid:**
```razor
<MudDataGrid T="ContactResponse"
             Items="_contacts"
             Filterable="false"
             SortMode="SortMode.Single"
             Hover="true"
             Dense="true">
    <Columns>
        <PropertyColumn Property="x => x.Name" Title="Nome" Sortable="true" />
        <PropertyColumn Property="x => x.Email" Title="Email" />
        <PropertyColumn Property="x => x.Phone" Title="Telefone" />
        <PropertyColumn Property="x => x.CompanyName" Title="Empresa" />
        <TemplateColumn Title="Tags">
            <CellTemplate>
                @foreach (var tag in context.Item.Tags)
                {
                    <MudChip T="string" Size="Size.Small" Color="Color.Default">@tag</MudChip>
                }
            </CellTemplate>
        </TemplateColumn>
        <TemplateColumn Title="Ações" Sortable="false">
            <CellTemplate>
                <MudIconButton Icon="@Icons.Material.Filled.Edit" Size="Size.Small"
                               OnClick="@(() => OpenEditDialog(context.Item))" />
                <MudIconButton Icon="@Icons.Material.Filled.Delete" Size="Size.Small"
                               Color="Color.Error"
                               OnClick="@(() => DeleteContact(context.Item))" />
            </CellTemplate>
        </TemplateColumn>
    </Columns>
    <PagerContent>
        <MudDataGridPager T="ContactResponse" PageSizeOptions="new[] { 25, 50 }" />
    </PagerContent>
</MudDataGrid>
```

**MudDialog para criação/edição:**
- Campos: Nome (obrigatório), Tipo (`MudSelect`: Pessoa / Empresa), Email, Telefone, Empresa (`MudSelect` com opções carregadas via `GetCompaniesAsync`), Tags (`MudTextField` com hint "separar por vírgula"), Notas (`MudTextField Lines="3"`)
- Botões no dialog: Cancelar e Salvar
- Ao salvar, chama `CreateContactAsync` ou `UpdateContactAsync` no `ApiGateway`, fecha o dialog e recarrega a lista
- Exibe `MudSnackbar` de sucesso ou erro após a operação

**Excluir contato:**
- Exibir `MudMessageBox` de confirmação antes de chamar `DeleteContactAsync`
- Após deletar, remover da lista local e exibir snackbar

**Paginação:**
- Controlada pelo `MudDataGrid` com `PagerContent` — dados são carregados em lote (até 50 por chamada ao `ApiGateway`) e exibidos com paginação client-side no grid

### CompaniesPage.razor — `@page "/dashboard/crm/companies"`

Estrutura análoga à `ContactsPage.razor`:

**MudDataGrid:**
- Colunas: Nome, CNPJ/VAT, Site, Telefone, Email, Tags, Ações
- Paginação e ordenação iguais à página de contatos

**MudDialog para criação/edição:**
- Campos: Nome (obrigatório), CNPJ/VAT, Site, Telefone, Email, Tags, Notas

### ApiGateway — novos métodos

Adicionar em `src/Triad.Io.Web/Services/ApiGateway.cs`:

```csharp
// Contatos
Task<List<ContactResponse>> GetContactsAsync(string token, int page = 1, string? search = null);
Task<ContactResponse> CreateContactAsync(string token, CreateContactRequest request);
Task<ContactResponse> UpdateContactAsync(string token, string id, UpdateContactRequest request);
Task<bool> DeleteContactAsync(string token, string id);

// Empresas
Task<List<CompanyResponse>> GetCompaniesAsync(string token, int page = 1, string? search = null);
Task<CompanyResponse> CreateCompanyAsync(string token, CreateCompanyRequest request);
Task<CompanyResponse> UpdateCompanyAsync(string token, string id, UpdateCompanyRequest request);
Task<bool> DeleteCompanyAsync(string token, string id);
```

Todos os métodos passam `Authorization: Bearer {token}` no header HTTP. Usar `Auth.AccessToken` injetando `AppAuthState` na página.

### NavMenu — habilitar CRM

Em `src/Triad.Io.Web/Components/Layout/NavMenu.razor`, substituir o `MudNavLink` CRM desabilitado por um grupo de navegação ativo:

```razor
<MudNavGroup Title="CRM" Icon="@Icons.Material.Filled.People" IconColor="Color.Primary" Expanded="false">
    <MudNavLink Href="/dashboard/crm" Match="NavLinkMatch.All"
                Icon="@Icons.Material.Filled.BarChart">Visão Geral</MudNavLink>
    <MudNavLink Href="/dashboard/crm/contacts"
                Icon="@Icons.Material.Filled.PersonOutline">Contatos</MudNavLink>
    <MudNavLink Href="/dashboard/crm/companies"
                Icon="@Icons.Material.Filled.Business">Empresas</MudNavLink>
</MudNavGroup>
```

Remover o item "Em breve" com `Disabled="true"` que está no lugar do CRM atualmente.

## Critérios de aceite

- [ ] `ContactsPage.razor` com `@page "/dashboard/crm/contacts"` criada e funcional
- [ ] `CompaniesPage.razor` com `@page "/dashboard/crm/companies"` criada e funcional
- [ ] `MudDataGrid` com paginação, ordenação por coluna e busca por nome/email funcionando
- [ ] `MudDialog` de criação e edição funciona sem navegação (modal inline)
- [ ] Exclusão com `MudMessageBox` de confirmação
- [ ] `MudChip` exibe tags de cada contato/empresa
- [ ] Banner de limite Basic visível quando contatos >= 80% de 500 (dado retornado pela API)
- [ ] `ApiGateway` com 8 novos métodos (4 para contatos, 4 para empresas)
- [ ] `Auth.AccessToken` usado em todas as chamadas ao `ApiGateway`
- [ ] NavMenu atualizado: `MudNavGroup` CRM ativo com 3 sub-links
- [ ] Tenant isolation garantida exclusivamente pelo backend (o frontend apenas passa o token JWT)
- [ ] `MudSnackbar` de sucesso/erro exibido após cada operação de escrita

## Contexto

- Depende de: TASK-021 (endpoints `/api/crm/contacts` e `/api/crm/companies` devem existir)
- Padrão de página Blazor: `src/Triad.Io.Web/Components/Pages/ChatPage.razor`
- NavMenu atual: `src/Triad.Io.Web/Components/Layout/NavMenu.razor`
- ApiGateway existente: `src/Triad.Io.Web/Services/ApiGateway.cs`
- Convenções UI: `knowledge/conventions/frontend.md`
