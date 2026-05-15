# Backlog

Gerenciamento de tarefas do projeto Triad.IO.

## Regra fundamental

**Nenhum agente executa qualquer trabalho sem uma tarefa registrada aqui.**

## Fluxo de uma tarefa

```
todo/ → active/ → done/
```

1. **todo/** — tarefa criada pelo PM, aguardando execução
2. **active/** — tarefa em andamento (mover ao delegar para especialista)
3. **done/** — tarefa concluída e aprovada pelo reviewer

## Nomenclatura

`TASK-{NNN}-{slug}.md`

Exemplos:
- `TASK-001-integrar-historico-chat.md`
- `TASK-002-criar-colecao-mongodb.md`

## Template

```markdown
---
id: TASK-{NNN}
title: {título claro e acionável}
status: todo|active|done
agent: backend-dev|ai-engineer|frontend-dev|infra-dev
priority: high|medium|low
created: {YYYY-MM-DD}
updated: {YYYY-MM-DD}
session: SESSION-{YYYY-MM-DD}-{HH-MM}
---

## Objetivo
{o que precisa ser feito e por quê}

## Critérios de aceite
- [ ] {critério mensurável 1}
- [ ] {critério mensurável 2}

## Contexto
{links para features, ADRs, convenções ou código relevante}

## Log de implementação
{preenchido pelo especialista ao executar}

## Revisão
{preenchido pelo reviewer}
```

## Tarefas ativas

| ID | Título | Agente | Prioridade |
|---|---|---|---|
| — | — | — | — |

## Próximas tarefas (todo) — Phase 7

| ID | Título | Agente | Prioridade |
|---|---|---|---|
| TASK-045 | ERP — Relatórios de pedidos e produtos exportáveis (CSV) | backend-dev | medium |
| TASK-046 | ERP — Suporte a múltiplas moedas com taxa de câmbio | fullstack | low |
| TASK-047 | Notificações por e-mail transacional | backend-dev | high |
| TASK-048 | Pesquisa global e Command Palette | fullstack | medium |
| TASK-049 | Testes de integração da API (xUnit + Testcontainers) | backend-dev | high |

### Resumo da Phase 7

A Phase 7 foca em qualidade, alcance e experiência avançada:

- **TASK-045** — Exportação CSV de pedidos e movimentações de estoque do ERP via streaming (Pro+). Depende de CsvHelper (TASK-035) e rate limiting (TASK-043).
- **TASK-046** — Multi-currency nos pedidos ERP: entidade `ExchangeRate`, taxa no momento da criação, conversão para moeda base no dashboard. MVP com taxas fixas em appsettings.
- **TASK-047** — E-mail transacional via MailKit: boas-vindas, convite, confirmação de pedido e alerta de estoque baixo. Mailhog no docker-compose para dev.
- **TASK-048** — Command Palette acessível via Ctrl+K: busca global em contatos, empresas e produtos ERP com debounce, navegação por teclado e ícones por tipo.
- **TASK-049** — Suíte de testes de integração com xUnit + Testcontainers MongoDB (18 testes cobrindo auth, CRM, ERP e rate limiting). Zero mocks de banco.

## Próximas tarefas (todo) — Phase 8

| ID | Título | Agente | Prioridade |
|---|---|---|---|
| TASK-050 | CRM — Calendário de atividades e tarefas | fullstack | medium |
| TASK-051 | Dashboard executivo consolidado (CEO view) | fullstack | high |
| TASK-052 | Relatório de produtividade da equipe | fullstack | medium |
| TASK-053 | CRM — Importação de contatos via CSV | fullstack | medium |
| TASK-054 | Modo de demonstração com dados fictícios | backend-dev | low |

### Resumo da Phase 8

A Phase 8 foca em visibilidade executiva, produtividade da equipe e facilidade de adoção:

- **TASK-050** — Calendário mensal de atividades CRM com grid 7x5, pills por tipo, painel do dia e botão de nova atividade pré-preenchido. Reusa `ActivityDialog` existente. Depende de TASK-022 e TASK-023.
- **TASK-051** — Dashboard executivo (CEO view) em `/dashboard/executive` com 5 KPI cards consolidando CRM + ERP, tabela de receita mensal e ações rápidas. Usa `Task.WhenAll` para consultas paralelas. Depende de TASK-028, TASK-037, TASK-033.
- **TASK-052** — Painel de produtividade por membro da equipe com MudDataGrid, taxa de conclusão em MudProgressLinear e filtro de período. Apenas Admin. Depende de TASK-022 e TASK-029.
- **TASK-053** — Importação bulk de contatos via CSV (Pro+): validação por linha, bulk insert, dialog de resultado com erros, template CSV para download. Limite de 500 linhas. Depende de TASK-021, TASK-023, TASK-035.
- **TASK-054** — Tenant de demo com seed de dados fictícios, endpoint público `POST /api/auth/demo` gerando JWT readonly com TTL 2h, e middleware bloqueando mutações (403) para role `demo_readonly`.

## Próximas tarefas (todo) — Phase 9

| ID | Título | Agente | Prioridade |
|---|---|---|---|
| TASK-055 | Gestão de planos e assinaturas self-service | fullstack | high |
| TASK-056 | Integração com Google Calendar via OAuth | backend-dev | low |
| TASK-057 | Dashboard mobile-first responsivo | frontend-dev | medium |
| TASK-058 | Permissões granulares por recurso (RBAC extenso) | backend-dev | medium |
| TASK-059 | Backup e exportação completa de dados do tenant | backend-dev | low |

### Resumo da Phase 9

A Phase 9 foca em monetização self-service, integrações externas, acessibilidade mobile e segurança avançada:

- **TASK-055** — Página de assinatura com plano atual, barras de uso, tabela comparativa de planos e fluxo de upgrade-request via webhook interno. Sem integração de pagamento no MVP.
- **TASK-056** — OAuth 2.0 com Google Calendar para usuários Pro/Enterprise: sync de atividades CRM (meetings/calls) como eventos no Google Calendar, com refresh token persistido por usuário.
- **TASK-057** — Revisão mobile-first de todas as páginas do dashboard: NavMenu colapsável via MudDrawer, cards responsivos com xs="12", tabelas com overflow-x e CSS media query.
- **TASK-058** — RBAC granular por módulo (CrmRead, CrmWrite, ErpRead, ErpWrite, ReportsAccess, TeamManagement) com `PermissionAuthorizationHandler` e dialog de edição em TeamPage.razor.
- **TASK-059** — Exportação completa do tenant em ZIP assíncrono (todos os CSVs das coleções), com polling de status, link de download e TTL de 24h no ExportJob.

## Próximas tarefas (todo) — Phase 10

| ID | Título | Agente | Prioridade |
|---|---|---|---|
| TASK-060 | Webhook outbound para eventos do tenant | backend-dev | medium |
| TASK-061 | Audit log de ações críticas | backend-dev | medium |
| TASK-062 | Notificações in-app com Blazor Server SignalR | fullstack | high |
| TASK-063 | Internacionalização completa (i18n) das páginas Blazor | frontend-dev | medium |
| TASK-064 | Multi-moeda e formatação regional nos valores monetários | backend-dev | low |
| TASK-065 | Módulo de administração do tenant | fullstack | high |
| TASK-066 | Módulo de administração geral da plataforma (Super Admin) | fullstack | high |
| TASK-067 | Exibição de banners publicitários no frontend (plano Basic) | frontend-dev | medium |
| TASK-068 | Tabela comparativa de planos | frontend-dev | medium |

### Resumo da Phase 10

A Phase 10 foca em integrações avançadas, observabilidade, experiência do usuário em tempo real e conformidade:

- **TASK-060** — Webhooks outbound: tenant registra até 5 URLs para receber eventos (`contact.created`, `deal.won`, `order.confirmed`) via HTTP POST com assinatura HMAC-SHA256 no header `X-Triad-Signature`. Retry 1x, fire-and-forget.
- **TASK-061** — Audit log com TTL de 365 dias: registra login, convite, exportação, mudança de branding e permissão em `audit_logs`. Endpoint `GET /api/audit` restrito a Admin. `IAuditLogService` injetado em AuthController, AccountController e ExportService.
- **TASK-062** — Sino de notificações in-app: `NotificationBell.razor` no AppBar com MudBadge, dropdown com timestamp relativo e polling a cada 30s via Timer descartável. Backend com `GET /api/notifications` e `POST /api/notifications/{id}/read`. Criação automática em deal.won, order.confirmed e user.invite.
- **TASK-063** — i18n completa: strings das páginas ExecutiveDashboard, TeamProductivity, Calendar, ContactsPage (import dialog) e BrandingPage migradas para `SharedResource.resx`. Traduções en-US e es-ES. Seletor de idioma no menu de perfil com preferência em localStorage + cookie.
- **TASK-064** — Multi-moeda: campo `CurrencyCode` no Account (default BRL). Endpoint `PUT /api/account/currency` (Admin). `CurrencyFormatterService` singleton formata BRL/USD/EUR. DTOs de SalesOrder, CrmDeal e ExecutiveSummary incluem campos `*Formatted`.
- **TASK-065** — Painel de administração do tenant em `/dashboard/admin` (Admin/Owner only): endpoints GET/PUT para security settings e custom types, `TenantSecuritySettings` e `TenantCustomTypes` embutidos no Account entity, `TenantAdminPage.razor` com 3 tabs (Visão Geral, Segurança, Tipos e Parametrizações).
- **TASK-066** — Super Admin da plataforma em `/superadmin`: role SuperAdmin + claim JWT, `SuperAdminMiddleware`, CRUD de feature flags e banners publicitários, endpoint `GET /api/ads/banners` filtrado por plano, layout `SuperAdminLayout.razor`. Depende de TASK-065.
- **TASK-067** — Exibição de banners publicitários para plano Basic: componente `AdBanner.razor` em Top e Sidebar, verificação de PlanCode, dismiss via localStorage, tracking de impressão fire-and-forget. Depende de TASK-066.
- **TASK-068** — Tabela comparativa de planos `PlanComparisonTable.razor`: colunas Basic/Pro/Enterprise com todas as features, highlight do plano atual, botão de upgrade contextual, integração na SubscriptionPage e responsividade mobile. Depende de TASK-055.

## Próximas tarefas (todo) — Phase 11

| ID | Título | Agente | Prioridade |
|---|---|---|---|
| TASK-069 | Two-Factor Authentication (2FA) via TOTP | backend-dev | high |
| TASK-070 | Onboarding wizard para novos tenants | fullstack | high |
| TASK-071 | Relatório financeiro consolidado (ERP) | fullstack | medium |

### Resumo da Phase 11

A Phase 11 foca em segurança avançada de autenticação, experiência de adoção de novos usuários e inteligência financeira no ERP:

- **TASK-069** — 2FA via TOTP: endpoints setup/verify/disable, login em dois passos com `mfaToken` short-lived, QR code na aba Segurança do Settings, 8 backup codes one-time. Usa biblioteca `OtpNet` (NuGet).
- **TASK-070** — Onboarding wizard: `MudDialog` fullscreen com `MudStepper` de 4 steps (empresa, primeiro contato, convite de colega, tela final). Aparece automaticamente no primeiro login via `MainLayout.razor`. Steps 2 e 3 têm Skip. Strings i18n desde o início.
- **TASK-071** — Relatório financeiro ERP: endpoint `GET /api/erp/reports/financial?year={year}` com `[RequiresPlan("pro")]`, agrega receita mensal, ticket médio, breakdown por status e top 5 produtos via `Task.WhenAll`. Página com seletor de ano, 4 KPI cards, tabela mensal com MudProgressLinear e tabela top produtos. Link no NavMenu ERP.

## Próximas tarefas (todo) — Phase 12

| ID | Título | Agente | Prioridade |
|---|---|---|---|
| TASK-072 | SSO com Google OAuth | fullstack | medium |
| TASK-073 | Log de atividade do usuário (user activity feed) | fullstack | low |
| TASK-074 | Temas visuais (dark mode e tema customizado) | frontend-dev | medium |

### Resumo da Phase 12

A Phase 12 foca em autenticação federada, visibilidade de ações do usuário e personalização visual da plataforma:

- **TASK-072** — SSO Google OAuth: login e registro via Google OAuth 2.0 / OIDC usando `Microsoft.AspNetCore.Authentication.Google`. Novo usuário tem conta criada automaticamente com `AuthProvider = "google"`. Botão "Entrar com Google" na tela de login Blazor.
- **TASK-073** — User activity feed: widget `ActivityFeedWidget.razor` com MudTimeline exibido no dashboard home. Backend usa coleção `audit_logs` existente filtrada por UserId via `GET /api/users/me/activity`. Audit log expandido para cobrir deal.created, contact.created e order.created. Depende de TASK-061.
- **TASK-074** — Dark mode e temas customizados: toggle lua/sol no AppBar, preferência persistida em localStorage via JS interop, `ThemeService` singleton centralizando `IsDarkMode` e `MudTheme`. Cor primária white-label do Account aplicada automaticamente no `MudThemeProvider`. Depende de TASK-041.

## Próximas tarefas (todo) — Phase 13

| ID | Título | Agente | Prioridade |
|---|---|---|---|
| TASK-075 | Integração com Stripe para assinaturas | backend-dev | high |
| TASK-076 | Documentação API com Swagger/OpenAPI | backend-dev | medium |
| TASK-077 | Pipeline de CI/CD com GitHub Actions | backend-dev | medium |
| TASK-078 | Observabilidade com OpenTelemetry | backend-dev | low |

### Resumo da Phase 13

A Phase 13 foca em monetização real, operacionalização da plataforma e observabilidade em produção:

- **TASK-075** — Integração Stripe: `StripeService` com Checkout Session e Customer Portal, endpoints `POST /api/billing/checkout`, `POST /api/billing/webhook` (HMAC), `GET /api/billing/portal`. Webhook atualiza PlanCode automaticamente. SubscriptionPage com botão "Assinar agora" via JSInterop. Preços Pro=199BRL / Enterprise=999BRL em appsettings.
- **TASK-076** — Swagger/OpenAPI: `AddOpenApi()` + SwaggerUI em development, JWT Bearer configurado no Swagger, `[ProducesResponseType]` nos endpoints principais, XML comments em DTOs, agrupamento por tag (`crm`, `erp`, `auth`). Cobre AuthController, CrmController, ErpController e AccountController.
- **TASK-077** — CI/CD GitHub Actions: três workflows — `ci.yml` (build + test em push/PR para main/develop, cache NuGet), `deploy.yml` (push para GHCR em merge para main com secrets Mongo e JWT), `pr-check.yml` (build + test em PR, comenta resultado). Docker images da API e Web publicadas no ghcr.io.
- **TASK-078** — OpenTelemetry: traces automáticos de HTTP (AspNetCore + HttpClient), custom `ActivitySource` em `CrmContactService`, `SalesOrderService` e `WebhookService`, métricas custom (logins, webhooks, contatos criados), logs JSON em Production, Jaeger no docker-compose para development.

## Próximas tarefas (todo) — Phase 14

| ID | Título | Agente | Prioridade |
|---|---|---|---|
| TASK-079 | Relatório de uso da plataforma (super admin analytics) | backend-dev | medium |
| TASK-080 | Exportação de relatórios em PDF | fullstack | medium |
| TASK-081 | Templates de email customizáveis | backend-dev | low |
| TASK-082 | Webhooks de entrada (inbound webhooks) | backend-dev | low |

### Resumo da Phase 14

A Phase 14 foca em inteligência operacional para o super admin, produtividade de exportação, customização de comunicação e integração com sistemas externos:

- **TASK-079** — Dashboard analítico exclusivo para SuperAdmin em `/superadmin/analytics`: KPI cards (total tenants, usuários, tenants ativos), distribuição de planos com MudProgressLinear, tabela top 10 tenants por volume e crescimento mensal de 6 meses. Backend usa agregações MongoDB paralelas via `Task.WhenAll`.
- **TASK-080** — Exportação PDF de relatórios usando `QuestPDF`: `PdfExportService` com geração de relatório financeiro ERP, produtividade de equipe e funil CRM. Endpoints retornam `application/pdf`. Botão "Exportar PDF" em `ErpFinancialReportPage.razor` e `TeamProductivityPage.razor`. Depende de TASK-071 e TASK-052.
- **TASK-081** — Templates de email customizáveis por tenant: entity `EmailTemplate` na collection `email_templates`, seeds para `order_confirmed`/`user_invited`/`welcome`, substituição de variáveis com sintaxe `{{variavel}}`, integração com SmtpEmailSender. `EmailTemplatesPage.razor` com editor dialog. Depende de TASK-047.
- **TASK-082** — Inbound webhooks: URL pública única por tenant via UUID (`POST /api/webhooks/inbound/{webhookKey}`), `MappingConfig` JSON para mapear campos do payload para Contact, `InboundWebhookProcessor` cria contato no tenant correspondente. Nova tab "Webhooks de Entrada" em `TenantAdminPage.razor`. Depende de TASK-021 e TASK-065.

## Próximas tarefas (todo) — Phase 15

| ID | Título | Agente | Prioridade | Status |
|---|---|---|---|---|
| TASK-083 | Importação em massa de contatos via CSV | fullstack | medium | todo |
| TASK-084 | Rate limiting na API | backend-dev | medium | todo |
| TASK-085 | Notificações em tempo real via SignalR | fullstack | medium | todo |
| TASK-086 | Dashboard home com widgets dinâmicos de dados reais | frontend-dev | medium | todo |

### Resumo da Phase 15

A Phase 15 foca em produtividade de importação de dados, segurança da API, comunicação em tempo real e qualidade da experiência inicial do dashboard:

- **TASK-083** — Importação bulk de contatos via CSV: endpoint `POST /api/crm/contacts/import` com `CsvImportService` (CsvHelper já instalado), validação por linha (Name obrigatório, Email/Phone/CompanyId/Tags opcionais), `InsertManyAsync`, retorno `{ imported, errors }`. UI com MudFileUpload e MudAlert de resultado em `ContactsPage.razor`. Limite de 1000 linhas.
- **TASK-084** — Rate limiting nativo ASP.NET Core: política global sliding window 100 req/min por IP; política `auth` fixed window 10 req/min para endpoints de login/register/refresh; política `webhook` 200 req/min para inbound webhooks. HTTP 429 com header `Retry-After` e body JSON. Alterações apenas em `Program.cs` e atributos de controllers existentes.
- **TASK-085** — Notificações push via SignalR: `NotificationHub` com `UserConnectionMap` (ConcurrentDictionary userId→connectionIds), `INotificationPusher` injetado em ErpController e CrmController para disparar push em new_order, new_contact e deal_moved. Frontend: `HubConnection` em `NotificationsPage.razor` e atualização em tempo real do badge no `NotificationBell` do MainLayout. Persiste em collection `Notifications` antes do push.
- **TASK-086** — Dashboard home com dados reais: substituir cards placeholder de `DashboardHome.razor` por widgets carregados em paralelo via `Task.WhenAll` (contatos, deals abertos, pedidos do mês, notificações pendentes). MudSkeleton durante carregamento. Seção de ações rápidas: "Novo Contato", "Novo Pedido", "Ver Pipeline". Todas as strings i18n. Cards responsivos (xs=12, sm=6, md=3).

## Próximas tarefas (todo) — Phase 16

| ID | Título | Agente | Prioridade |
|---|---|---|---|
| TASK-087 | Endpoint PDF para relatório de produtividade da equipe | backend-dev | medium |
| TASK-088 | Testes unitários para serviços core | backend-dev | medium |
| TASK-089 | Página de perfil do usuário | fullstack | medium |
| TASK-090 | Busca global no dashboard | fullstack | low |

### Resumo da Phase 16

A Phase 16 foca em completar lacunas de backend, qualidade de código e experiência do usuário:

## Próximas tarefas (todo) — Phase 17

| ID | Título | Agente | Prioridade |
|---|---|---|---|
| TASK-091 | Redesign visual inspirado no n8n (dark theme, Inter, sidebar contrastante) | frontend-dev | high |

### Resumo da Phase 17

A Phase 17 foca em renovação visual completa da plataforma:

- **TASK-091** — Redesign inspirado no n8n.io: nova dark palette (`#101014` background, `#16161f` sidebar, `#FF6D5A` primário), tipografia Inter via Google Fonts, dot grid no content area, cards com borda sutil `1px solid #2a2a3d`, inputs com fundo diferenciado `#1e1e2e`. Alterações em `TriadTheme.cs`, `site.css`, `MainLayout.razor` e `_Layout.cshtml`. Toda funcionalidade e i18n preservadas.

- **TASK-087** — Endpoint backend `GET /api/reports/team-productivity/pdf?days=` que estava faltando: usa `PdfExportService.GenerateTeamProductivityPdf` existente (TASK-080), busca UserAccounts + CrmActivities + CrmDeals do tenant em paralelo e retorna `application/pdf`. Sem alterações de frontend (botão já existe desde TASK-080).
- **TASK-088** — Suíte de testes unitários: novo projeto `src/Triad.Io.Tests` com xUnit + Moq + FluentAssertions; mínimo 20 testes cobrindo `EmailTemplateService` (substituição de variáveis, upsert), `PlanLimitService` (limites Basic/Pro/Enterprise), `JwtTokenService` (geração e decodificação de claims) e `InboundWebhookProcessor` (mapeamento de campos). Zero dependência de MongoDB real.
- **TASK-089** — Página de perfil `UserProfilePage.razor` em `/dashboard/profile`: avatar com iniciais, edição de DisplayName, troca de senha (BCrypt), status MFA com link para segurança e seletor de idioma reutilizado. Backend: `PUT /api/users/me/profile` e `POST /api/users/me/change-password`. Link "Perfil" no menu do avatar em MainLayout. 8 chaves i18n.
- **TASK-090** — Busca global `GlobalSearch.razor` no AppBar: `MudAutocomplete` com debounce 300ms chamando `GET /api/search?q=&limit=10` que busca em paralelo CrmContacts, CrmCompanies, SalesOrders e ErpProducts; retorna `SearchResultItem { Type, Id, Title, Subtitle, Url }`; seleção navega para URL do item. 6 chaves i18n.
## PrÃ³ximas tarefas (todo) â€” Phase 18

| ID | TÃ­tulo | Agente | Prioridade | Status |
|---|---|---|---|---|
| TASK-099 | Migracoes Mongo versionadas e explicitas | infra-dev | medium | todo |
| TASK-100 | Bootstrap do Mongo alinhado ao runtime | infra-dev | low | todo |
| TASK-101 | Health signal da API mais representativo | infra-dev | medium | todo |
| TASK-102 | CRM propostas e contratos | fullstack | high | active |
| TASK-103 | ERP financeiro e fluxo de caixa | backend-dev | high | active |
| TASK-104 | ERP compras e fornecedores | backend-dev | medium | active |
| TASK-105 | IA com streaming e tool use | ai-engineer | high | active |
| TASK-106 | Agentes de IA configuraveis e fluxos | ai-engineer | medium | active |
| TASK-107 | API publica com chaves de acesso | backend-dev | medium | active |
| TASK-108 | Billing e assinatura com estado unico | backend-dev | high | active |
| TASK-109 | Permissoes granulares aplicadas nas rotas | backend-dev | high | active |
| TASK-110 | Cobertura de testes criticos expandida | backend-dev | medium | active |
| TASK-111 | Acessibilidade e empty states do dashboard | frontend-dev | medium | active |
| TASK-112 | Onboarding e settings com persistencia real | fullstack | medium | active |
| TASK-113 | Surface branding, hero e analytics | frontend-dev | low | active |

### Resumo da Phase 18

A Phase 18 consolida os proximos blocos estruturais que ainda faltam no produto:

- **TASK-099** a **TASK-101** tratam da base local e observabilidade.
- **TASK-102** a **TASK-109** completam as lacunas funcionais do CRM, ERP, IA, billing e permissoes.
- **TASK-110** reforca o que ja existe com cobertura de teste em caminhos criticos.
- **TASK-111** a **TASK-113** fecham acessibilidade, persistencia real de fluxos e as superficies publicas/branding.

## Proximas tarefas (todo) - Phase 19

| ID | Titulo | Agente | Prioridade | Status |
|---|---|---|---|---|
| TASK-114 | Financeiro - importacao OFX/CNAB e conciliacao bancaria | backend-dev | medium | todo |
| TASK-115 | Financeiro - PIX/boletos/cobrancas (integracao bancaria) | backend-dev | low | todo |
| TASK-116 | Fiscal (Fase 5+) - certificado A1/A3, matriz fiscal e operacoes | backend-dev | low | todo |
| TASK-117 | Estoque (Pro+) - etiquetas, transportadoras, importacao de notas e MRP | backend-dev | low | todo |
| TASK-118 | Agenda unificada (CRM/ERP) - calendario operacional e visoes | fullstack | low | todo |
| TASK-119 | Onboarding por segmento (CPF/CNPJ+CNAE) com seed de dados exemplo | fullstack | high | todo |
| TASK-120 | Revisao radical do layout com referencias MarketUP e n8n | frontend-dev | high | todo |
| TASK-121 | Auditoria paridade Roadmap x Requisitos x Entregue | pm | high | todo |
| TASK-122 | Alinhar documentacao (requisitos/modelo Mongo) e nomenclatura tenant | backend-dev | high | todo |
| TASK-123 | Onboarding salvar nome empresa/workspace em Account.DisplayName | fullstack | high | todo |
| TASK-124 | Stripe documentacao de config dev (secrets/price ids) | backend-dev | high | todo |

### Resumo da Phase 19

A Phase 19 cobre gaps de paridade identificados no benchmark (MarketUP) que fazem sentido para evoluir o Triad.IO, sem incluir PDV/Loja Virtual/marketplaces (mantidos como futuro fora do escopo atual).
