# Triad.IO — Roadmap de Produto

**Versão**: 1.0
**Data**: 2026-05-13

---

## Visão geral

```
Fase 1 ✓   Fase 2       Fase 3       Fase 4        Fase 5
Fundação → CRM Basic → ERP Basic → Pro Completo → Enterprise
```

---

## Fase 1 — Fundação *(concluída)*

**Objetivo**: Plataforma funcional com auth, IA e shell do produto.

| Entregável | Status |
|---|---|
| Auth multi-step (registro, verificação email, senha, termos) | ✓ |
| JWT Bearer + sessão no Web | ✓ |
| Chat IA com Gemini + OpenAI fallback | ✓ |
| Histórico de conversa persistido no MongoDB | ✓ |
| Multi-tenant com AccountId + TenantPrefix | ✓ |
| Planos de assinatura (seed: Basic/Pro/Enterprise) | ✓ |
| Dashboard com sidebar e navegação base | ✓ |
| Landing page responsiva | ✓ |
| Docker Compose para desenvolvimento local | ✓ |

**Planos habilitados**: Basic (com funcionalidades limitadas à IA básica)

---

## Fase 2 — CRM Basic *(próxima)*

**Objetivo**: Dar ao usuário Basic a capacidade de gerenciar contatos e tarefas comerciais.
**Horizon**: 6–8 semanas
**Plano alvo**: Basic (contatos limitados a 500) + Pro (ilimitado)

### Features

| Feature | Plano | Task |
|---|---|---|
| CRUD de Contatos (pessoa física e jurídica) | Basic+ | TASK-021 |
| CRUD de Empresas / Contas | Basic+ | TASK-021 |
| Atividades e Tarefas por contato | Basic+ | TASK-022 |
| Listagem e busca de contatos (UI) | Basic+ | TASK-023 |
| Dashboard CRM (cards de resumo) | Basic+ | TASK-024 |
| Enforcement de limite de 500 contatos no Basic | Basic | TASK-025 |

### Entidades MongoDB novas
- `crm_contacts`
- `crm_companies`
- `crm_activities`

---

## Fase 3 — ERP Basic *(~3 meses)*

**Objetivo**: Financeiro simples para que o usuário Basic controle o fluxo de caixa.
**Plano alvo**: Basic (financeiro simples) + Pro (DRE e centros de custo)

### Features planejadas

- Lançamentos financeiros (receita/despesa) com categoria e vencimento
- Fluxo de caixa mensal (visão de calendário ou lista)
- Categorias financeiras configuráveis
- Saldo atual e projeção simples
- Exportação CSV (Pro)

### Entidades MongoDB novas
- `erp_transactions`
- `erp_categories`

---

## Fase 4 — Pro Completo *(~5 meses)*

**Objetivo**: Entregar o valor completo do plano Pro — CRM avançado + ERP integrado.

### CRM Pro
- Pipeline de vendas Kanban com múltiplas fases
- Propostas e contratos com geração de PDF
- Importação de contatos via CSV
- Campos customizáveis em contatos
- Relatórios de funil de conversão

### ERP Pro
- Centros de custo e recorrências automáticas
- DRE simplificado
- Estoque e produtos com movimentações
- Pedidos de compra e fornecedores
- Exportação CSV/Excel

### Plataforma Pro
- Convite de usuários por email
- Roles e permissões por módulo
- Chat IA com contexto CRM/ERP (acesso a dados reais do tenant)
- 2FA (TOTP)
- Alertas por email

### Entidades MongoDB novas
- `crm_pipelines`, `crm_opportunities`
- `crm_proposals`, `crm_contracts`
- `erp_products`, `erp_stock_movements`
- `erp_suppliers`, `erp_purchase_orders`
- `role_permissions`
- `notifications`

---

## Fase 5 — Enterprise *(~9 meses)*

**Objetivo**: Plataforma para redes e franquias com IA configurável pelo usuário.

### Multi-tenant Enterprise
- Múltiplos tenants por conta (filiais, franquias, unidades)
- Painel de gestão consolidada (visão do grupo)
- Isolamento de dados entre filiais

### IA Configurável
- Usuário configura contexto do agente (setor, tom, regras de negócio)
- Criação de agentes especializados por módulo
- Fluxos de automação acionados por eventos do CRM/ERP
- Relatórios em linguagem natural

### Integrações
- API pública REST com autenticação por API key
- Webhooks de saída configuráveis por evento
- NF-e / NFS-e (integração com SEFAZ via parceiro)

### Entidades MongoDB novas
- `ai_flows`, `ai_agent_configs`
- `api_keys`
- `webhook_configs`

---

## Backlog futuro (sem fase definida)

- App mobile (React Native ou MAUI)
- RH simplificado (ponto, férias, folha de pagamento)
- E-commerce / loja online
- Integração com plataformas de pagamento (Stripe, PagSeguro)
- Marketplace de templates de agentes IA
