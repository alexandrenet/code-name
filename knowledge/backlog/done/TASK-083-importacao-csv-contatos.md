---
id: TASK-083
title: Importação em massa de contatos via CSV
status: done
agent: fullstack
priority: medium
phase: 15
created: 2026-05-13
updated: 2026-05-13
---

## Objetivo

Permitir importação em massa de contatos CRM via upload de arquivo CSV, com validação por linha, bulk insert e relatório de erros.

## Backend

- Endpoint `POST /api/crm/contacts/import` — multipart/form-data com campo `file` (.csv)
- `CsvImportService` usando CsvHelper (já instalado no projeto)
- Validar headers obrigatórios/opcionais: `Name` (required), `Email` (optional), `Phone` (optional), `CompanyId` (optional), `Tags` (optional)
- Processar cada linha: mapear para `CrmContact`, validar Name não vazio, e-mail com formato válido se presente
- Bulk insert com `InsertManyAsync` para linhas válidas
- Retornar `{ imported: N, errors: [{ row: int, reason: string }] }`
- Respeitar TenantId do JWT — nunca importar para outro tenant
- Limite de 1000 linhas por upload (retornar 400 se excedido)

## Domain

Nenhuma nova entidade necessária — reutiliza `CrmContact` existente.

## Frontend

- Em `ContactsPage.razor`, adicionar botão "Importar CSV" (MudButton, variant Outlined)
- Ao clicar, abrir MudDialog com:
  - `MudFileUpload` aceitando apenas `.csv`
  - Botão "Importar" que chama `POST /api/crm/contacts/import`
  - MudProgressLinear indeterminado durante upload
- Após resposta, fechar dialog e exibir MudAlert na página:
  - Success: "N contatos importados com sucesso" (verde)
  - Com erros: listar erros por linha em MudAlert warning
  - Falha total: MudAlert error
- Recarregar lista de contatos após importação bem-sucedida

## i18n

Adicionar as seguintes chaves em todos os 3 arquivos .resx (`SharedResource.resx`, `SharedResource.es.resx`, `SharedResource.pt-BR.resx`):

| Chave | PT-BR | ES |
|---|---|---|
| `Crm_ImportCsv` | Importar CSV | Importar CSV |
| `Crm_ImportSuccess` | {0} contatos importados com sucesso | {0} contactos importados correctamente |
| `Crm_ImportErrors` | {0} linha(s) com erro: | {0} línea(s) con error: |

## Critérios de aceite

- [ ] Upload de CSV válido cria N contatos no tenant correto
- [ ] Linhas com Name vazio são rejeitadas e reportadas por número de linha
- [ ] Linhas com e-mail inválido são rejeitadas e reportadas
- [ ] CSV com mais de 1000 linhas retorna 400 antes de processar
- [ ] UI exibe resultado (imported + errors) em MudAlert
- [ ] Strings visíveis ao usuário usam IStringLocalizer

## Dependências

- TASK-021 (CrmContact entity e CrmController)
- TASK-023 (ContactsPage.razor existente)
