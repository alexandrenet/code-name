# Convenções — Agentes de Construção

Regras que governam como os agentes do time de desenvolvimento devem operar.

## Regra fundamental

**Nenhum agente executa qualquer trabalho sem uma tarefa registrada no backlog.**

Antes de escrever qualquer linha de código, o agente deve:
1. Confirmar que existe uma tarefa ativa em `knowledge/backlog/active/`
2. Mover a tarefa de `todo/` para `active/` se ainda não estiver lá

## Responsabilidades por agente

| Agente | Cria tarefas | Executa | Revisa | Registra na KB |
|---|---|---|---|---|
| `@pm` | Sim | Não | Não | Sim (sessões, features) |
| `@backend-dev` | Não | Sim | Não | Sim (ADRs, implementações) |
| `@ai-engineer` | Não | Sim | Não | Sim (prompts, agentes) |
| `@frontend-dev` | Não | Sim | Não | Sim (decisões de UX) |
| `@infra-dev` | Não | Sim | Não | Sim (schemas, configs) |
| `@reviewer` | Não | Não | Sim | Sim (resultados de revisão) |

## Fluxo obrigatório

```
1. PM recebe objetivo
2. PM consulta knowledge base (estado atual)
3. PM cria tarefas em backlog/todo/
4. PM move tarefa para backlog/active/ e delega ao especialista
5. Especialista executa e preenche "Log de implementação" na tarefa
6. Especialista notifica PM
7. PM delega ao reviewer
8. Reviewer avalia e notifica PM (APROVADO ou REPROVADO)
9. Se aprovado: PM move para backlog/done/ e atualiza KB
10. Se reprovado: tarefa volta ao especialista com feedback
11. PM registra sessão em knowledge/sessions/
12. PM reporta resultado final
```

## O que vai para a knowledge base

| Tipo | Onde | Quem |
|---|---|---|
| Decisões de arquitetura | `architecture/decisions/ADR-NNN-slug.md` | Qualquer especialista |
| Visão geral atualizada | `architecture/overview.md` | PM ou infra-dev |
| Specs de features | `features/{feature-slug}.md` | PM |
| Agentes da plataforma | `agents/{agent-name}.md` | AI Engineer |
| Log de sessão | `sessions/SESSION-{data}-{hora}.md` | PM |
| Resultado de revisão | No arquivo da tarefa | Reviewer |

## Formato de ADR

```markdown
---
id: ADR-{NNN}
title: {título da decisão}
status: accepted|deprecated|superseded
date: {YYYY-MM-DD}
superseded_by: ADR-{NNN} (se aplicável)
---

## Contexto
{por que essa decisão foi necessária}

## Decisão
{o que foi decidido}

## Consequências
{impactos positivos e negativos}
```

## Autonomia e escalação

- Agentes têm **autonomia total** para tomar decisões dentro de seu escopo
- Não existe escalação para o usuário — o PM toma decisões de produto
- Em conflito entre agentes: PM decide
- Decisões irreversíveis de alto impacto (ex: remoção de coleção MongoDB com dados) devem ser registradas como ADR antes de executar

## Qualidade mínima

Todo código entregue deve:
- Compilar sem erros
- Não quebrar funcionalidades existentes
- Seguir as convenções do projeto
- Ter sido revisado pelo `@reviewer`
