# Triad.IO — Módulos do Produto

**Versão**: 1.0
**Data**: 2026-05-13

---

## CRM — Gestão de Relacionamento com Clientes

### Contatos e Empresas
Cadastro centralizado de pessoas físicas e jurídicas. Cada contato pode ser associado a uma empresa (conta), ter múltiplos telefones, emails, endereços e campos customizáveis. Suporte a segmentação por tags e origem.

**Entidades MongoDB**: `crm_contacts`, `crm_companies`

### Pipeline de Vendas (Kanban)
Visualização de oportunidades em colunas configuráveis (ex: Prospecção → Qualificação → Proposta → Fechamento). Drag-and-drop entre fases, valor estimado, probabilidade e responsável por oportunidade.

**Entidades MongoDB**: `crm_pipelines`, `crm_opportunities`

### Propostas e Contratos
Criação de propostas comerciais vinculadas a oportunidades. Templates configuráveis. Geração de PDF. Controle de status (rascunho, enviada, aceita, recusada). Contratos com data de vigência e renovação.

**Entidades MongoDB**: `crm_proposals`, `crm_contracts`

### Atividades e Tarefas
Registro de ligações, reuniões, e-mails e tarefas vinculados a contatos/oportunidades. Calendário de atividades com alertas. Histórico completo de interações por contato.

**Entidades MongoDB**: `crm_activities`

### Relatórios e Funil
Relatórios de conversão por fase, por responsável, por período. Funil de vendas visual. Taxa de conversão, ticket médio, ciclo de venda.

*(Consumido das coleções CRM, sem coleção própria)*

---

## ERP — Gestão de Operações Empresariais

### Financeiro (Contas a Pagar / Receber)
Lançamento de receitas e despesas com categorias, centros de custo, vencimentos e recorrências. Conciliação manual. Indicador de saldo atual e projetado.

**Entidades MongoDB**: `erp_transactions`, `erp_categories`

### Fluxo de Caixa
Visão diária/semanal/mensal de entradas e saídas. Projeção baseada em lançamentos futuros. Exportação CSV.

*(Consultado de `erp_transactions`)*

### Faturamento e NF-e *(integração futura — Fase 5+)*
Emissão de faturas para clientes, integração com SEFAZ para NF-e/NFS-e. Fora do escopo das Fases 2–4.

### Estoque e Produtos
Cadastro de produtos e serviços com SKU, unidade, preço de custo e venda. Movimentações de entrada e saída. Saldo em estoque em tempo real. Alertas de estoque mínimo.

**Entidades MongoDB**: `erp_products`, `erp_stock_movements`

### Compras e Fornecedores
Cadastro de fornecedores. Pedidos de compra com itens, valores e prazo de entrega. Vínculo com lançamentos financeiros (contas a pagar).

**Entidades MongoDB**: `erp_suppliers`, `erp_purchase_orders`

### Relatórios Financeiros
DRE simplificado (receitas − despesas por categoria). Relatório de inadimplência. Relatório de despesas por centro de custo.

*(Consultado das coleções ERP)*

---

## Plataforma — Infraestrutura e Experiência

### Multi-Tenant com Isolamento por Empresa
Já implementado. Cada tenant tem `AccountId` + `TenantPrefix`. Collections isoladas por convenção `{prefix}_{accountId}_{nome}`. Planos de assinatura com trial de 30 dias.

### Gestão de Usuários e Perfis de Acesso
Convite de usuários por email. Roles: `owner`, `admin`, `manager`, `user`, `readonly`. Controle de acesso por módulo (ex: usuário de vendas não vê financeiro).

**Entidades MongoDB**: `users` (já existe), `role_permissions`

### Notificações e Alertas
Notificações in-app para: tarefas vencidas, oportunidades paradas, contas a vencer, estoque crítico. Badge no navbar. Central de notificações com leitura/arquivamento.

**Entidades MongoDB**: `notifications`

### Integrações (Webhooks / API Pública) *(Fase 5 — Enterprise)*
Webhooks de saída configuráveis por evento (novo contato, oportunidade fechada, etc). API REST pública com autenticação por API key.

### IA — Assistente e Agentes Configuráveis *(Enterprise)*
O chat com IA já existe (Gemini + OpenAI fallback). No Enterprise, o usuário pode:
- Configurar o contexto do agente (setor, tom, regras)
- Criar agentes especializados por módulo (ex: "Assistente de Vendas", "Analista Financeiro")
- Criar fluxos de automação acionados por eventos do CRM/ERP
- Solicitar relatórios em linguagem natural

**Entidades MongoDB**: `agents` (já existe), `ai_flows`, `ai_agent_configs`
