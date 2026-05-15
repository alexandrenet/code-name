# Triad.IO — Escopo do Produto

**Versão**: 1.0
**Data**: 2026-05-13
**Autor**: PM

---

## O que é o Triad.IO

Triad.IO é uma plataforma SaaS multi-tenant que unifica **CRM**, **ERP** e **IA conversacional** em um único produto modular. É projetada para pequenas e médias empresas que precisam de controle comercial e financeiro sem a complexidade de sistemas legados.

O nome "Triad" reflete os três pilares do produto:
1. **Relacionamento** (CRM — clientes, vendas, oportunidades)
2. **Operação** (ERP — financeiro, estoque, compras)
3. **Inteligência** (IA — assistente configurável, automações, relatórios)

---

## Para quem é

- **Pequenas empresas** (1–3 usuários) que precisam organizar contatos e financeiro básico → plano Basic
- **Empresas em crescimento** (equipes de 5–20 pessoas) que precisam de pipeline de vendas e ERP integrado → plano Pro
- **Redes e franquias** (múltiplas unidades, filiais, grupos) que precisam de isolamento por tenant e IA customizável → plano Enterprise

O produto é **genérico por design**: funciona para empresas de serviços, varejo, indústria, saúde, educação — qualquer negócio que gerencie clientes e operações financeiras.

---

## Proposta de valor

| Problema comum | Como o Triad.IO resolve |
|---|---|
| CRM caro e complexo (Salesforce, HubSpot) | CRM pragmático com o que realmente importa |
| ERP engessado com implantação longa | ERP plug-and-play, sem migrations, MongoDB flexível |
| IA genérica que não conhece o negócio | IA treinada nos dados do próprio tenant |
| Múltiplos sistemas sem integração | CRM + ERP + IA na mesma plataforma |
| Custos altos para pequenas empresas | Plano Basic a $29/mês com funcionalidade real |

---

## Diferenciação de mercado

1. **IA integrada nativamente** — não é um chatbot externo: ela acessa os dados do CRM/ERP do tenant em tempo real
2. **Multi-tenant com isolamento forte** — isolamento por `AccountId + TenantPrefix`, pronto para franquias e SaaS B2B
3. **Sem ORM, MongoDB document model** — schema flexível permite personalização por setor sem migrations
4. **Stack moderna e enxuta** — .NET 10 + Bootstrap 5, sem dependências pesadas, deploy via Docker em qualquer cloud
5. **Planos progressivos** — empresa começa no Basic e cresce para Enterprise sem trocar de sistema

---

## O que o produto NÃO é (fora de escopo v1)

- NF-e / SPED fiscal (integração futura, Fase 5+)
- E-commerce / loja online (fora do roadmap atual)
- RH / Folha de pagamento (fora do roadmap atual)
- API pública para terceiros (planejada para Enterprise, Fase 5)
- App mobile nativo (o dashboard web é responsivo)
