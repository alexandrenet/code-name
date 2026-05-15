---
id: TASK-048
title: Pesquisa global e Command Palette
status: done
agent: fullstack
priority: medium
phase: 7
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Implementar uma barra de pesquisa global acessível via Ctrl+K que busca contatos, empresas
e produtos do ERP. Exibe resultados em dropdown com navegação por teclado.

## Backend

### Endpoint

`GET /api/search?q={term}&limit=10` (requer auth):

Busca em paralelo com `Task.WhenAll`:
1. Contacts: `Name` ou `Email` regex case-insensitive (máximo 3 resultados)
2. Companies: `Name` regex (máximo 3 resultados)
3. ErpProducts: `Name` ou `SKU` regex (máximo 4 resultados)

Retorno:
```json
{
  "results": [
    { "type": "contact", "id": "...", "label": "João Silva", "subtitle": "joao@email.com", "href": "/dashboard/crm/contacts?highlight=..." },
    { "type": "company", "id": "...", "label": "ACME Corp", "subtitle": "empresa", "href": "..." },
    { "type": "product", "id": "...", "label": "Produto X", "subtitle": "SKU-001", "href": "..." }
  ]
}
```

Mínimo de 2 caracteres em `q`. Retornar 400 se abaixo disso.

Criar `GlobalSearchService` em `src/Triad.Io.Api/Services/`.

## Frontend

### Componente `CommandPalette.razor`

`src/Triad.Io.Web/Components/Shared/CommandPalette.razor`:

- Listener global de teclado via `IJSRuntime` para Ctrl+K
- Ao ativar: exibir `MudDialog` com `MudTextField` de busca
- Debounce de 300ms após última tecla antes de chamar API
- Resultados exibidos em lista com ícone por tipo (Person, Business, Inventory)
- Navegação por teclado (↑↓ para selecionar, Enter para navegar, Esc para fechar)
- Click em resultado navega para `href` e fecha o dialog

### Integração em `MainLayout.razor`

Adicionar `<CommandPalette />` no layout. Adicionar ícone de busca na AppBar que também abre o palette.

### JS para atalho global

`wwwroot/js/keyboard.js`:
```javascript
document.addEventListener('keydown', (e) => {
  if ((e.ctrlKey || e.metaKey) && e.key === 'k') {
    e.preventDefault();
    DotNet.invokeMethodAsync('Triad.Io.Web', 'OpenCommandPalette');
  }
});
```

## Critérios de aceite

- [ ] `GET /api/search?q=` retorna resultados de 3 tipos em paralelo
- [ ] Mínimo 2 caracteres (400 se abaixo)
- [ ] CommandPalette.razor abre com Ctrl+K
- [ ] Debounce de 300ms antes de chamar API
- [ ] Ícones diferenciados por tipo de resultado
- [ ] Navegação por teclado funciona (↑↓ Enter Esc)
- [ ] Incluído em MainLayout.razor
- [ ] Ícone de busca na AppBar

## Dependências

- TASK-021 (contacts/companies collections devem existir)
- TASK-033 (ErpProducts deve existir)
