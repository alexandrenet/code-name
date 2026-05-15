---
id: TASK-092
title: Restruturação profunda do layout e componentes com base no n8n
status: done
agent: frontend-dev
priority: high
phase: 17
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Reestruturar profundamente a interface do Triad.IO tomando o n8n como referência de arquitetura visual, não apenas de cores. O foco deve ser no esqueleto da aplicação, na hierarquia dos componentes e na densidade da experiência.

## Escopo

### 1. Shell da aplicação

- Separar claramente a experiência autenticada em um workspace com:
  - header superior compacto
  - sidebar lateral persistente e contrastante
  - área central de trabalho em largura controlada
  - painéis contextuais quando fizer sentido
- Remover a sensação de “card central” como padrão de todas as páginas
- Reorganizar o layout para priorizar navegação rápida e contexto persistente

### 2. Estrutura de navegação

- Refatorar `MainLayout.razor` para um padrão mais próximo do editor do n8n:
  - header com ações primárias, busca e estado do usuário
  - sidebar com grupos, estados ativos e seções bem definidas
  - conteúdo principal com comportamento de workspace
- Revisar `NavMenu.razor` para agrupar itens por domínio e reduzir ruído visual
- Avaliar a necessidade de um painel secundário/inspector em páginas estratégicas

### 3. Componentes base

- Redesenhar componentes recorrentes para um vocabulário visual único:
  - cards e surfaces
  - botões primários/secundários
  - inputs e selects
  - tabs, chips e badges
  - empty states e páginas de detalhe
- Diminuir a dependência de “blocos soltos” e reforçar componentes compósitos

### 4. Páginas críticas

- Ajustar pelo menos as páginas centrais para o novo shell:
  - dashboard
  - chat
  - perfil
  - configurações
  - admin/tenant
  - super admin
- Garantir que as páginas aproveitem a nova hierarquia e não pareçam apenas “conteúdo dentro de um card”

### 5. Autenticação

- Manter a nova linguagem escura, mas revisar a composição para alinhar com o padrão geral do produto
- Evitar que auth pareça uma ilha visual fora do sistema

## Critérios de aceite

- [ ] O produto deixa de depender de uma composição baseada em cards centrados por padrão
- [ ] O workspace autenticado tem header, sidebar e conteúdo claramente separados
- [ ] O layout lembra a lógica de editor/workspace do n8n, não apenas sua paleta
- [ ] Os principais componentes seguem um sistema visual consistente
- [ ] Dashboard, chat e áreas administrativas continuam funcionais
- [ ] A experiência mantém densidade e leitura rápida em desktop

## Referências

- n8n repo oficial: https://github.com/n8n-io/n8n
- Estrutura `packages/frontend/editor-ui/src/app/layouts`
- Estrutura `packages/frontend/editor-ui/src/app/components`

## Delegação

Delegado pelo @pm para @frontend-dev em 2026-05-14. Execução autônoma conforme knowledge/conventions/agents.md.
