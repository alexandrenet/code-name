# Triad.IO — Matriz de Assinaturas

**Versão**: 1.0
**Data**: 2026-05-13

---

## Limites por Plano

| Recurso | Basic | Pro | Enterprise |
|---|---|---|---|
| Preço mensal | $29 | $99 | $299 |
| Usuários | até 3 | ilimitados (1 tenant) | ilimitados (multi-tenant) |
| Tenants (filiais/franquias) | 1 | 1 | ilimitados |
| Armazenamento de arquivos | 2 GB | 20 GB | 100 GB |
| Suporte | Email (48h) | Email prioritário (24h) | Dedicado (4h) |

---

## Módulo CRM

| Feature | Basic | Pro | Enterprise |
|---|---|---|---|
| Contatos (até 500) | ✓ | ✓ | ✓ |
| Contatos ilimitados | ✗ | ✓ | ✓ |
| Empresas / Contas | ✓ | ✓ | ✓ |
| Tags e segmentação | ✓ | ✓ | ✓ |
| Campos customizáveis em contatos | ✗ | ✓ | ✓ |
| Importação de contatos (CSV) | ✗ | ✓ | ✓ |
| Histórico de atividades por contato | ✓ | ✓ | ✓ |
| Tarefas e agendamentos | ✓ | ✓ | ✓ |
| Pipeline de vendas (Kanban) | ✗ | ✓ | ✓ |
| Múltiplos pipelines | ✗ | ✗ | ✓ |
| Propostas e contratos | ✗ | ✓ | ✓ |
| Templates de proposta | ✗ | ✓ | ✓ |
| Geração de PDF de proposta | ✗ | ✓ | ✓ |
| Relatórios de funil de vendas | ✗ | ✓ | ✓ |
| Relatórios personalizados (IA) | ✗ | ✗ | ✓ |

---

## Módulo ERP

| Feature | Basic | Pro | Enterprise |
|---|---|---|---|
| Contas a pagar e receber | ✓ | ✓ | ✓ |
| Categorias financeiras | ✓ | ✓ | ✓ |
| Fluxo de caixa (visão mensal) | ✓ | ✓ | ✓ |
| Centros de custo | ✗ | ✓ | ✓ |
| Recorrências automáticas | ✗ | ✓ | ✓ |
| DRE simplificado | ✗ | ✓ | ✓ |
| Exportação CSV/Excel | ✗ | ✓ | ✓ |
| Estoque e produtos | ✗ | ✓ | ✓ |
| Alertas de estoque mínimo | ✗ | ✓ | ✓ |
| Pedidos de compra | ✗ | ✓ | ✓ |
| Fornecedores | ✗ | ✓ | ✓ |
| Faturamento / NF-e | ✗ | ✗ | Futuro (Fase 5+) |
| Relatórios financeiros avançados | ✗ | ✓ | ✓ |
| Relatórios personalizados (IA) | ✗ | ✗ | ✓ |

---

## Plataforma

| Feature | Basic | Pro | Enterprise |
|---|---|---|---|
| Multi-tenant (1 empresa) | ✓ | ✓ | ✓ |
| Multi-tenant (filiais/franquias) | ✗ | ✗ | ✓ |
| Convite de usuários | ✗ | ✓ | ✓ |
| Roles e permissões por módulo | ✗ | ✓ | ✓ |
| Notificações in-app | ✓ | ✓ | ✓ |
| Alertas por email | ✗ | ✓ | ✓ |
| Chat IA (assistente básico) | ✓ | ✓ | ✓ |
| Chat IA com contexto CRM/ERP | ✗ | ✓ | ✓ |
| Agentes IA configuráveis pelo usuário | ✗ | ✗ | ✓ |
| Fluxos de automação (IA triggers) | ✗ | ✗ | ✓ |
| Webhooks de saída | ✗ | ✗ | ✓ |
| API pública (REST + API key) | ✗ | ✗ | ✓ |
| 2FA (TOTP) | ✗ | ✓ | ✓ |

---

## Notas de implementação

- Limites de contatos (500 no Basic) são enforçados no backend na criação — retornar HTTP 402 com mensagem de upgrade
- Limite de usuários (3 no Basic) verificado ao enviar convite
- Features de Pro/Enterprise retornam HTTP 403 com `X-Upgrade-Required: pro|enterprise` para facilitar o frontend exibir modal de upgrade
- NF-e documentada como futura para não bloquear venda do Enterprise hoje
