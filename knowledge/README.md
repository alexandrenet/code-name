# Triad.IO — Knowledge Base

Base de conhecimento centralizada do projeto. Tudo que acontece no projeto passa por aqui.
Em caso de reconstrução total, este diretório é a única fonte de verdade necessária.

## Princípios

- **Tudo registrado**: decisões, implementações, sessões, agentes, convenções
- **Backlog primeiro**: nada é executado sem uma tarefa registrada
- **Recuperabilidade**: é possível recriar o sistema inteiro a partir deste diretório

## Estrutura

```
knowledge/
  README.md                    ← este arquivo (índice geral)

  backlog/
    todo/                      ← tarefas aguardando execução
    active/                    ← tarefas em andamento
    done/                      ← tarefas concluídas

  architecture/
    overview.md                ← visão geral do sistema
    decisions/                 ← ADRs (Architecture Decision Records)

  features/                    ← especificações de features

  conventions/
    backend.md                 ← padrões .NET / ASP.NET Core
    frontend.md                ← padrões Razor / Bootstrap / JS
    mongodb.md                 ← padrões MongoDB
    agents.md                  ← como os agentes devem operar

  agents/                      ← definição dos agentes da plataforma (os que os usuários usam)

  sessions/                    ← log de sessões de trabalho dos agentes de construção
```

## Como usar

### Criar uma tarefa
Salve em `backlog/todo/TASK-{NNN}-{slug}.md` usando o template:

```markdown
---
id: TASK-{NNN}
title: {título}
status: todo
agent: {backend-dev|ai-engineer|frontend-dev|infra-dev}
priority: {high|medium|low}
created: {YYYY-MM-DD}
updated: {YYYY-MM-DD}
---

## Objetivo
## Critérios de aceite
## Contexto
```

### Registrar uma decisão de arquitetura
Salve em `architecture/decisions/ADR-{NNN}-{slug}.md`:

```markdown
---
id: ADR-{NNN}
title: {título}
status: accepted|deprecated|superseded
date: {YYYY-MM-DD}
---

## Contexto
## Decisão
## Consequências
```

### Registrar um agente da plataforma
Salve em `agents/{agent-name}.md` com system prompt, política e configuração.

### Registrar uma sessão
Salve em `sessions/SESSION-{YYYY-MM-DD}-{HH-MM}.md` ao final de cada ciclo de trabalho.

## Estado atual do projeto

Consulte `architecture/overview.md` para o estado completo da aplicação.
