# Triad.IO — Visão Geral da Arquitetura

**Última atualização**: 2026-05-12
**Estado**: Baseline inicial (pré-evolução de IA)

## O que é

Plataforma SaaS multi-tenant onde clientes constroem aplicações com assistência de IA conversacional.

## Projetos

| Projeto | Tipo | Porta | Responsabilidade |
|---|---|---|---|
| `Triad.Io.Api` | Web API | 5100 | Backend REST, regras de negócio, IA |
| `Triad.Io.Web` | MVC | 5300 | Dashboard autenticado (usuários) |
| `Triad.Io.Site` | Razor Pages | 5200 | Landing page pública |
| `Triad.Io.Domain` | Class Library | — | Modelos de domínio compartilhados |

## Stack

- **Runtime**: .NET 10
- **Frameworks**: ASP.NET Core Web API, MVC, Razor Pages
- **Banco**: MongoDB (driver oficial, sem ORM)
- **Auth**: JWT Bearer HS256, PBKDF2 para senhas
- **IA**: Gemini (padrão) + OpenAI (fallback)
- **Frontend**: Bootstrap 5, Razor Views, JavaScript vanilla
- **Localização**: pt-BR, en, es (RESX + cookie)
- **Infraestrutura local**: Docker Compose

## Padrões de arquitetura

### Isolamento multi-tenant
- Toda entidade tenant-scoped: `AccountId` + `TenantPrefix`
- Queries sempre filtradas por tenant
- Collections custom por tenant: `{prefix}_{accountId}_{nome}`

### Autenticação
- JWT com claims: `tenant_id`, `tenant_prefix`, `role`, email, nome
- Sessão no Web: cookie HttpOnly + session ASP.NET Core
- `access_token` armazenado em session key

### MongoDB
- Acesso centralizado via `MongoContext`
- Indexes, limpezas legadas e seeds aplicados por migrações versionadas no `MongoMigrationRunner`
- Execuções registradas em `schema_migrations`; schema continua flexível, com campos obrigatórios por convenção

### Chat / IA (estado atual — baseline)
- 5 ações hardcoded com pattern matching de string
- Confirmação two-stage: proposta → aprovação → execução
- `AiChatClient` implementado (Gemini + OpenAI) mas **não chamado** no fluxo atual
- Sem histórico de conversa (stateless por mensagem)
- Sem tool use / function calling

## Coleções MongoDB

| Coleção | Entidade | Tenant-scoped |
|---|---|---|
| `accounts` | Account | Não |
| `users` | UserAccount | Sim |
| `agents` | AiAgent | Não |
| `plans` | SubscriptionPlan | Não |
| `account_plan_subscriptions` | AccountPlanSubscription | Sim |
| `account_menu_items` | AccountMenuItem | Sim |
| `registration_requests` | RegistrationRequest | Não |
| `password_reset_requests` | PasswordResetRequest | Não |
| `term_agreements` | TermAgreement | Sim |
| `email_verification_codes` | EmailVerificationCode | Não |
| `{prefix}-collection-generated-artifacts` | GeneratedArtifact | Sim (por nome) |

## Fluxo de onboarding

1. Dados (país, documento, nome, telefone, email)
2. Verificação de email (código 6 dígitos, 15 min, 5 tentativas)
3. Definição de senha (mín. 8 caracteres)
4. Aceite de termos (PDF localizado)
5. Criação de Account + UserAccount + plano trial 30 dias

## Planos (seed)

| Plano | Preço | Features |
|---|---|---|
| Basic | $29/mês | chat-basic, limited-agents |
| Pro | $99/mês | chat-advanced, agent-management, runtime-artifacts |
| Enterprise | $299/mês | all |

## Agentes da plataforma (seed)

| Agente | Provider | Plano | Status |
|---|---|---|---|
| Basic Assistant | Gemini | Basic | Ativo |

## Decisões de arquitetura

Ver `decisions/` para ADRs formais.

## O que ainda não existe

- Histórico de conversa persistido
- Tool use / function calling na IA
- Streaming de respostas
- 2FA (TOTP)
- Convite de usuários
- Testes automatizados
- CI/CD
