---
id: TASK-005
title: Integrar AiChatClient no fluxo de chat
status: done
agent: ai-engineer
priority: high
created: 2026-05-12
updated: 2026-05-12
session: SESSION-2026-05-12-23-30
---

## Objetivo
Atualmente o chat só faz pattern matching de string e nunca chama o Gemini. Quando nenhuma ação estruturada é identificada, o sistema retorna erro genérico. O AiChatClient está implementado mas não é chamado.

Integrar o AiChatClient para que mensagens que não correspondam a nenhuma ação estruturada sejam encaminhadas ao Gemini, com contexto do agente (policy) e histórico da conversa.

## Critérios de aceite
- [x] Mensagens sem ação mapeada são respondidas pelo Gemini (não retornam erro)
- [x] O system prompt inclui a policy do agente (AllowedActions, ForbiddenActions, KnowledgeBase)
- [x] O histórico da conversa (últimas N mensagens) é incluído no contexto enviado ao Gemini
- [x] Ações estruturadas (consult_plan_status, list_menu_items, etc.) continuam funcionando como antes
- [x] Erros de quota/API são tratados graciosamente com mensagem amigável
- [x] AiChatClient registrado no DI em Program.cs

## Contexto
- `src/Triad.Io.Api/AI/AiChatClient.cs` — cliente já implementado para Gemini e OpenAI
- `src/Triad.Io.Api/AI/IAiChatClient.cs` — interface
- `src/Triad.Io.Api/Controllers/ChatController.cs` — fluxo atual (linha 112-121 é onde retorna erro quando não há ação)
- `src/Triad.Io.Api/Options/AiProvidersOptions.cs` — configuração dos providers
- Convenções: `knowledge/conventions/backend.md`

## Log de implementação

**Data:** 2026-05-12
**Agente:** ai-engineer

### Arquivos modificados

- `src/Triad.Io.Api/Contracts/ChatRequest.cs` — adicionado campo `History: List<ChatHistoryEntry>` e tipo `ChatHistoryEntry { Role, Content }`.
- `src/Triad.Io.Api/AI/IAiChatClient.cs` — atualizada assinatura de `GenerateResponseAsync` para aceitar `IReadOnlyList<ChatHistoryEntry> history`.
- `src/Triad.Io.Api/AI/AiChatClient.cs` — implementação atualizada: removido `BuildPrompt` (redundante), adicionados `BuildGeminiContents` e `BuildOpenAiMessages` que montam os turnos de histórico; Gemini usa formato `contents` com roles `user`/`model`; OpenAI intercala mensagens de histórico entre system e user atual.
- `src/Triad.Io.Api/Controllers/ChatController.cs` — injetado `IAiChatClient`; bloco "sem ação" agora chama `aiChatClient.GenerateResponseAsync` com tenantId, agent, mensagem, modelo e histórico; exceções são capturadas e retornam mensagem amigável em português.
- `src/Triad.Io.Web/Services/ApiGateway.cs` — `SendChatAsync` aceita `IReadOnlyList<ChatHistoryItemViewModel>? history`; serializa entradas não-erro no payload enviado à API.
- `src/Triad.Io.Web/Controllers/DashboardController.cs` — antes de chamar `SendChatAsync`, monta `historyForContext` com as últimas 20 mensagens não-erro do histórico da sessão.

### DI
`IAiChatClient / AiChatClient` já estava registrado em `Program.cs` via `AddHttpClient<IAiChatClient, AiChatClient>()` — nenhuma alteração necessária.

### Decisões
- Histórico limitado a 20 mensagens no Web antes de enviar à API (controle de tamanho de contexto).
- Mensagens com `IsError = true` são excluídas do histórico enviado ao modelo.
- Para Gemini, system prompt é enviado como primeiro turno `user` seguido de resposta `model` confirmando, pois a API Gemini não tem campo `system` nativo no formato `contents`.
- Erros de quota já tratados dentro de `AiChatClient` com mensagem amigável; demais exceções capturadas no controller retornam mensagem genérica sem stack trace.

## Revisão

**Data:** 2026-05-12
**Revisor:** @reviewer
**Resultado:** REPROVADO

### Bloqueadores (impedem aprovação)

#### 1. Secrets reais expostos em `appsettings.json` (CRÍTICO)
O arquivo `src/Triad.Io.Api/appsettings.json` contém chaves de API reais hardcoded:
- `AiProviders.Gemini.ApiKey`: chave começando com `AIzaSy...`
- `AiProviders.OpenAi.ApiKey`: chave começando com `sk-proj-...`

Isso viola diretamente a convenção de segurança do backend: _"Secrets NUNCA em appsettings.json — usar variáveis de ambiente ou user-secrets"_. Este arquivo é versionado no git e qualquer pessoa com acesso ao repositório tem acesso às chaves. Ambas as chaves devem ser invalidadas imediatamente e substituídas por `SET_IN_SECRET`, com os valores reais gerenciados por variáveis de ambiente ou user-secrets.

**Nota:** `appsettings.Development.json` e `appsettings.Production.json` já seguem o padrão correto (`SET_IN_SECRET`). O problema está exclusivamente no `appsettings.json` base.

### Não-bloqueadores (melhorias recomendadas)

#### 2. `BuildFallback` expõe `tenantId` e `message` na resposta ao cliente
`AiChatClient.cs` linha 178:
```
return $"[{agent.Provider}] fallback: {reason} Tenant: {tenantId}. Message: {message}.{detail}";
```
Quando `EnableFallbackResponses = true`, a resposta enviada ao frontend inclui o `tenantId` interno e o conteúdo da mensagem do usuário — informação operacional que não deve ir para o cliente. Recomendado retornar mensagem genérica em português igual ao tratamento de exceção no controller.

#### 3. `History` não tem validação de tamanho/conteúdo em `ChatRequest`
`ChatRequest.History` é uma `List<ChatHistoryEntry>` sem nenhum limite declarado. Um cliente malicioso pode enviar uma lista com centenas de entradas, inflando o payload da API e o contexto enviado à IA sem custo extra do lado do Web. Recomendado adicionar `[MaxLength(20)]` ou validação equivalente no `ChatRequest`.

#### 4. `Role` em `ChatHistoryEntry` não é validado
O campo `Role` aceita qualquer string. Um valor inválido poderia causar comportamento inesperado no BuildGeminiContents/BuildOpenAiMessages (um role não reconhecido é mapeado para `"user"` silenciosamente, o que é aceitável, mas deveria ser documentado ou assertado).

### Itens aprovados

- Histórico limitado a 20 mensagens no lado Web antes do envio (DashboardController L104-107) — correto.
- Mensagens `IsError = true` excluídas do histórico — correto.
- Sem stack traces em respostas ao cliente — correto (controller captura exceção e retorna mensagem genérica).
- `IAiChatClient` registrado via `AddHttpClient` — correto.
- Tratamento de quota Gemini (429 / RESOURCE_EXHAUSTED) com mensagem amigável — correto.
- Ações estruturadas (consult_plan_status, list_menu_items, etc.) continuam no mesmo fluxo — preservado.
- Nomenclatura e estrutura seguem as convenções do projeto.
- `CancellationToken` propagado até a chamada HTTP — correto.

### Ação necessária

O bloqueador #1 (secrets reais em `appsettings.json`) deve ser corrigido antes da aprovação:
1. Revogar/rotacionar imediatamente as chaves `AIzaSy...` e `sk-proj-...` expostas.
2. Substituir os valores no `appsettings.json` por `SET_IN_SECRET`.
3. Garantir que os valores reais estejam apenas em variáveis de ambiente ou user-secrets local.
