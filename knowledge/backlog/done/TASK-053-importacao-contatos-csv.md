---
id: TASK-053
title: CRM — Importação de contatos via CSV
status: done
agent: fullstack
priority: medium
phase: 8
created: 2026-05-12
updated: 2026-05-12
completedAt: 2026-05-12
---

## Objetivo

Permitir que usuários Pro/Enterprise importem contatos em bulk via CSV. O sistema valida
cada linha, importa válidas e retorna relatório com erros por linha.

## Backend

### Endpoint `POST /api/crm/contacts/import`
Protegido com `[RequiresPlan("pro")]`. Aceita `multipart/form-data` com campo `file` (CSV).

**Colunas esperadas no CSV (case-insensitive):**
Name (obrigatório), Email, Phone, CompanyName, Tags (separadas por vírgula), Notes

**Lógica:**
1. Ler CSV com CsvHelper (já instalado)
2. Para cada linha: validar Name não vazio; se inválida, registrar erro com número da linha
3. Inserir contatos válidos em bulk (`InsertManyAsync`)
4. Retornar: `{ imported: N, errors: [{ line: N, message: "..." }] }`

Máximo de 500 contatos por arquivo — retornar 400 se ultrapassar.

## Frontend

### Botão de importação em `ContactsPage.razor`
Adicionar `MudFileUpload` (ou `InputFile`) para upload do CSV.

Após importação: exibir `MudDialog` de resultado:
- "X contatos importados com sucesso"
- Lista de erros com número de linha (se houver)

### Template CSV para download
Link para baixar CSV de exemplo:
```razor
<MudButton Href="/templates/contacts-import-template.csv" download>
    Baixar modelo CSV
</MudButton>
```

Criar arquivo `wwwroot/templates/contacts-import-template.csv` com cabeçalhos e 2 linhas exemplo.

## Critérios de aceite
- [ ] `POST /api/crm/contacts/import` aceita CSV via multipart
- [ ] Valida Name obrigatório por linha
- [ ] Limite de 500 linhas (400 se ultrapassar)
- [ ] Bulk insert com InsertManyAsync
- [ ] Retorna contagem de importados + lista de erros por linha
- [ ] `[RequiresPlan("pro")]` ativo
- [ ] Dialog de resultado em ContactsPage.razor
- [ ] Template CSV disponível em wwwroot

## Dependências
- TASK-021, TASK-023, TASK-035 (CsvHelper já instalado)
