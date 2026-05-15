---
id: TASK-068
title: Tabela comparativa de planos
status: done
agent: frontend-dev
priority: medium
phase: 10
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Componente visual de comparação entre planos Basic/Pro/Enterprise mostrando features, limites e preços. Integrado na SubscriptionPage e disponível como componente reutilizável.

## Frontend

- Componente `PlanComparisonTable.razor` em `Components/Shared/`
- Estrutura: tabela com linhas = features, colunas = Basic / Pro / Enterprise
- Linhas da tabela:

  | Feature | Basic | Pro | Enterprise |
  |---|---|---|---|
  | Preço mensal | Grátis | R$ 199 | R$ 999 |
  | Contatos | 500 | 5.000 | Ilimitado |
  | Usuários | 3 | 10 | Ilimitado |
  | CRM completo | ✓ | ✓ | ✓ |
  | Pipeline de Deals | — | ✓ | ✓ |
  | Importação CSV | — | ✓ | ✓ |
  | Analytics CRM | — | ✓ | ✓ |
  | White-label | — | — | ✓ |
  | Exportação de dados | — | Pro | ✓ |
  | Suporte prioritário | — | — | ✓ |
  | SLA garantido | — | — | ✓ |

- Coluna do plano atual: highlight com MudPaper colorido e chip "Plano atual"
- Botão "Solicitar upgrade" em cada coluna (desabilitado na coluna do plano atual e em planos inferiores)
- Parâmetro `@Parameter CurrentPlan` para saber qual coluna destacar
- Integrar em `SubscriptionPage.razor`: substituir os 3 cards de plano pelo componente `PlanComparisonTable`
- Também disponível como modal em outros pontos da app (ex: quando usuário tenta acessar feature bloqueada pelo plano)

## Critérios de aceite

- [x] PlanComparisonTable.razor com todas as linhas de feature
- [x] Coluna do plano atual destacada visualmente
- [x] Botão de upgrade contextual (desabilitado onde não aplicável)
- [x] Integrado na SubscriptionPage substituindo os cards atuais
- [x] Responsivo (overflow-x scroll no mobile)
- [x] Strings externalizadas para SharedResource (i18n)

## Dependências

- TASK-055 (SubscriptionPage deve existir)
