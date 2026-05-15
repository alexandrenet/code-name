---
id: TASK-113
title: Surface branding, hero e analytics
status: active
agent: frontend-dev
priority: low
phase: 18
created: 2026-05-14
updated: 2026-05-15
---

## Objetivo

Completar as superficies publicas e de marketing que ainda estao conceituais ou incompletas.

## Critérios de aceite

- [ ] O hero do site usa ativo visual real
- [ ] As paginas de erro ficam brandizadas
- [ ] O banner publicitario fecha o tracking de clique/impressao
- [ ] As telas publicas mantem consistencia com a identidade do produto

## Contexto

- `src/Triad.Io.Site/Pages/Index.cshtml`
- `src/Triad.Io.Web/Views/Shared/Error.cshtml`
- `src/Triad.Io.Site/Pages/Error.cshtml`
- `src/Triad.Io.Web/Components/Shared/AdBanner.razor`

## Log de implementacao

Owner: frontend-dev
Progress:
- AdBanner: tracking separado de impressao e clique (API calls distintas):
  - Impressao: `POST api/ads/banners/{id}/impression`
  - Clique: `POST api/ads/banners/{id}/click`

Next: (P12) Fechar hero do site com ativo visual real e brandizar paginas de erro (Web + Site).


## Revisao
