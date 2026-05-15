---
id: TASK-120
title: Revisao radical do layout (shell + auth + paginas) com referencias MarketUP e n8n
status: todo
agent: frontend-dev
priority: high
phase: 19
created: 2026-05-14
updated: 2026-05-14
---

## Objetivo

Revisar e refazer a estrutura de layout do Triad.IO (shell do dashboard + autenticacao/onboarding) porque o estado atual nao ficou satisfatorio. A revisao deve usar como referencia visual e estrutural os prints fornecidos de MarketUP e n8n.

## Escopo

- Shell do produto (dashboard): header, sidebar, area de conteudo, paineis auxiliares, densidade de informacao e hierarquia.
- Fluxos de autenticacao/onboarding: pagina de login/cadastro e wizard (estrutura e composicao).
- Componentes base: botoes, inputs, cards/paineis, grids, toolbars e estados vazios.

## Referencias (prints)

- MarketUP (portal, login/cadastro, home e tela de pedido): prints anexados no chat.
- n8n (cadastro): print anexado no chat.

## Criterios de aceite

- [ ] Definir uma grade/estrutura consistente para:
  - [ ] Sidebar com icones + labels (modo compact/expand), estados ativo/hover, grupos (CRM/ERP/IA/Admin)
  - [ ] Header com busca global, atalhos e menu de usuario (sem poluicao visual)
  - [ ] Conteudo com largura controlada + opcao de painel lateral contextual (quando fizer sentido)
- [ ] Ajustar densidade: menos "cards soltos", mais superficies e toolbars (layout operacional, nao landing).
- [ ] Garantir responsividade real: mobile-first (sidebar vira drawer, header compacto, sem overflow de texto).
- [ ] Padronizar componentes:
  - [ ] Inputs com tamanhos/espacamentos consistentes
  - [ ] Tabelas/listas com cabecalho fixo e acoes previsiveis
  - [ ] Empty states coerentes com o tom do produto
- [ ] Revisar paginas criticas para coerencia visual:
  - [ ] Dashboard home
  - [ ] Chat
  - [ ] CRM contatos
  - [ ] Settings/onboarding
- [ ] Nao degradar acessibilidade: contraste, foco visivel, navegacao por teclado, labels/aria.
- [ ] Validacao manual: capturar screenshots antes/depois (local) para comparar estrutura.

## Arquivos candidatos (na base atual)

- `src/Triad.Io.Web/Components/Layout/MainLayout.razor`
- `src/Triad.Io.Web/Components/Layout/NavMenu.razor`
- `src/Triad.Io.Web/Components/Pages/DashboardHome.razor`
- `src/Triad.Io.Web/Components/Pages/ChatPage.razor`
- `src/Triad.Io.Web/Components/Pages/Crm/ContactsPage.razor`
- `src/Triad.Io.Web/Components/Pages/SettingsPage.razor`
- `src/Triad.Io.Web/Components/Shared/OnboardingWizard.razor`
- `src/Triad.Io.Web/wwwroot/css/layout.css`
- `src/Triad.Io.Web/wwwroot/css/components.css`
- `src/Triad.Io.Web/wwwroot/css/site.css`
- `src/Triad.Io.Web/wwwroot/css/pages/auth.css`

## Log de implementacao


## Revisao

