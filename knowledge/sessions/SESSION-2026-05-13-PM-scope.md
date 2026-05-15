---
date: 2026-05-13
objective: Definição de escopo do produto Triad.IO — CRM + ERP modular com planos Basic/Pro/Enterprise (TASK-020)
tasks: [TASK-020, TASK-021, TASK-022, TASK-023, TASK-024, TASK-025, TASK-026]
status: completed
---

## O que foi feito

### Documentos de produto criados (`knowledge/product/`)

1. **scope.md** — Visão geral: o que é o Triad.IO (CRM + ERP + IA), para quem é (Basic: 1–3 usuários, Pro: equipes, Enterprise: redes/franquias), proposta de valor (IA integrada nativa, multi-tenant forte, MongoDB flexível) e diferenciadores de mercado.

2. **modules.md** — Catálogo completo de módulos planejados com descrição técnica e entidades MongoDB de cada módulo: CRM (contatos, empresas, pipeline kanban, propostas/contratos, atividades, relatórios), ERP (financeiro, estoque, compras/fornecedores, relatórios), Plataforma (multi-tenant, usuários/roles, notificações, webhooks, IA configurável).

3. **subscription-matrix.md** — Tabela detalhada com 40+ features cruzadas pelos 3 planos. Limites definidos: Basic = 500 contatos, 3 usuários, 2 GB; Pro = ilimitado (1 tenant), 20 GB; Enterprise = multi-tenant ilimitado, 100 GB. Notas de implementação técnica (HTTP 402 para limites, 403 + header para features bloqueadas).

4. **roadmap.md** — 5 fases mapeadas com entregáveis, entidades MongoDB e plano-alvo por fase: Fase 1 (Fundação, concluída), Fase 2 (CRM Basic, ~6–8 sem), Fase 3 (ERP Basic, ~3 meses), Fase 4 (Pro Completo, ~5 meses), Fase 5 (Enterprise, ~9 meses).

### Tasks da Fase 2 — CRM Basic abertas

| Task | Título | Agente | Prioridade |
|---|---|---|---|
| TASK-021 | CRM — CRUD de Contatos e Empresas (backend) | backend-dev | high |
| TASK-022 | CRM — Atividades e Tarefas por Contato (backend) | backend-dev | high |
| TASK-023 | CRM — Views Razor para Contatos e Empresas (frontend) | frontend-dev | high |
| TASK-024 | CRM — Dashboard com cards de resumo e tarefas pendentes | frontend-dev | medium |
| TASK-025 | CRM — Enforcement de limites de plano por tenant | backend-dev | high |
| TASK-026 | CRM — Indexes MongoDB e seed de categorias iniciais | infra-dev | medium |

## Decisões tomadas

- **Limite Basic**: 500 contatos (não 1.000 como sugerido na task original) — mais conservador, incentiva upgrade mais cedo
- **Enforcement via HTTP 402**: padronizado para limites de quota; HTTP 403 + header `X-Upgrade-Required` para features bloqueadas — facilita tratamento no frontend
- **PlanLimitService com cache**: 5 minutos de cache em memória para evitar queries na coleção `plans` a cada request CRM
- **TASK-026 separada para infra**: indexes e seeds são responsabilidade do infra-dev, não do backend-dev que implementa os services — separação clara de responsabilidade
- **NF-e explicitamente Fase 5+**: documentado como futuro para não bloquear venda do Enterprise antes de estar disponível
- **IA no Enterprise**: o chat com Gemini já existe — o diferencial Enterprise é permitir que o usuário configure o contexto e crie agentes especializados nos dados do próprio CRM/ERP

## Pendências

- TASK-021 a TASK-026 estão no backlog `todo/` aguardando delegação para os agentes
- Validar preços ($29/$99/$299) com stakeholders — usados do seed existente, podem não refletir estratégia de Go-to-Market real
- Definir ADR formal para a decisão de enforcement de planos (candidato: `architecture/decisions/ADR-004-plan-enforcement.md`)
