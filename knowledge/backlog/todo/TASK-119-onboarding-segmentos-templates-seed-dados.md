---
id: TASK-119
title: Onboarding por segmento - selecao, sugestao por CNAE e seed de dados exemplo por tenant
status: todo
agent: fullstack
priority: high
phase: 19
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

No onboarding do Triad.IO, coletar o **segmento de atuacao** do usuario e inicializar o tenant com **templates e dados de exemplo** pre-carregados (segment seed), para que o usuario receba o sistema "em uso" com uma base inicial.

Regras de escolha do segmento:
- Se o usuario estiver logando/cadastrando com **CPF**: o usuario **escolhe** o segmento (sem sugestao automatica obrigatoria).
- Se o usuario estiver logando/cadastrando com **CNPJ**: a partir do **CNAE**, o sistema **sugere** o segmento mais adequado, mas o cliente pode **trocar** por qualquer segmento.
- Deve existir opcao **Blank/Empty**: nao replica templates/dados, tenant nasce vazio.

## Criterios de aceite

- [ ] Definir lista de segmentos pre-estabelecidos (catalogo interno) com `id`, `nome`, `descricao`, `tags`, `icone` (quando aplicavel) e `status` (ativo/inativo).
- [ ] Definir opcao `Blank/Empty` como um segmento especial (ou flag) que desabilita seed de dados.
- [ ] Onboarding coleta:
  - [ ] Tipo de documento (CPF/CNPJ) e validacoes basicas
  - [ ] Segmento escolhido (ou `Blank/Empty`)
  - [ ] Quando CNPJ: CNAE informado ou derivado (se o fluxo atual ja captura) e sugestao automatica do segmento
- [ ] Implementar mecanismo de sugestao por CNAE:
  - [ ] Tabela de mapeamento `cnae -> segmento` (N para 1, com confianca/prioridade)
  - [ ] Retornar `segment_suggested_id` e permitir override do usuario
- [ ] Criar modelo para templates de segmento:
  - [ ] `SegmentTemplate` com metadados e versao (`templateVersion`)
  - [ ] `SeedBundle` (colecoes e documentos) para replicacao por tenant
  - [ ] Permitir evolucao por versao (nao quebrar seeds antigos)
- [ ] Seed por tenant:
  - [ ] Ao finalizar onboarding e criar `AccountId/TenantPrefix`, aplicar o seed do segmento escolhido
  - [ ] Replicar para as colecoes do tenant respeitando isolamento (`TenantPrefix`/`AccountId`)
  - [ ] Garantir idempotencia: reprocessar nao duplica (ou bloqueia seed repetido)
  - [ ] Registrar auditoria: `seed_applied_at`, `seed_segment_id`, `seed_version`
- [ ] Exemplo de segmento: **Oficina mecanica**
  - [ ] Criar dados de exemplo minimos:
    - [ ] Clientes de exemplo
    - [ ] Veiculos de exemplo (se a entidade existir; caso nao exista ainda, registrar como dependencia)
    - [ ] Pecas/produtos e servicos cadastrados
    - [ ] Fornecedores cadastrados
    - [ ] Ordens de servico em estados: aberta, em andamento e finalizada (se a entidade existir; caso nao exista ainda, registrar como dependencia)
    - [ ] Orcamentos
    - [ ] Pagamentos/recebimentos (quando ERP financeiro existir)
    - [ ] Painel de agendamento/agenda com itens previstos (quando agenda existir)
- [ ] Para cada segmento ativo, existir um pacote seed equivalente (mesmo que minimo).
- [ ] UX de onboarding:
  - [ ] Explicar claramente que os dados sao exemplos e podem ser apagados
  - [ ] Permitir optar por `Blank/Empty`
- [ ] Testes:
  - [ ] Testes unitarios para mapeamento CNAE -> segmento
  - [ ] Testes de seed idempotente e isolamento por tenant

## Dependencias/Observacoes

- Esta task cria uma base para "verticalizacao" do produto; alguns segmentos podem exigir entidades que ainda nao existem no Triad.IO.
- Quando um segmento depender de entidades inexistentes (ex.: veiculos, OS), registrar sub-tasks/epics por segmento para criar o minimo necessario.
- Integra com `TASK-118` (Agenda unificada) e com o ERP financeiro (`TASK-103`) para seeds mais completos.

## Referencias

- Benchmark de segmentos: `docs/requirements/marketup_erp_requisitos.md` (segmentos e agrupamentos)
- Requisitos Triad.IO: `docs/requirements/triad_io_requisitos.md`
- Backlog atual: `knowledge/backlog/README.md`

## Log de implementacao


## Revisao

