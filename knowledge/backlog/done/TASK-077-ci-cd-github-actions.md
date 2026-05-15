---
id: TASK-077
title: Pipeline de CI/CD com GitHub Actions
status: done
agent: backend-dev
priority: medium
phase: 13
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Configurar pipeline de CI/CD automatizado com GitHub Actions para build, testes e deploy.

## DevOps

- Criar `.github/workflows/ci.yml`:
  - Trigger: push/PR para `main` e `develop`
  - Jobs: build (.NET), test (xUnit com Testcontainers), build Docker image
  - Usar `ubuntu-latest`, `dotnet 10.x`
  - Cache de NuGet packages
  - Publicar test results como artefatos
- Criar `.github/workflows/deploy.yml`:
  - Trigger: push para `main` (merge)
  - Buildar imagem Docker da API e do Web
  - Push para GitHub Container Registry (ghcr.io)
  - Variáveis: `MONGO_CONNECTION_STRING`, `JWT_SIGNING_KEY` como secrets
- Criar `.github/workflows/pr-check.yml`:
  - Trigger: PR para qualquer branch
  - Apenas build + test (sem deploy)
  - Comentar resultado no PR

## Critérios de aceite

- [ ] ci.yml build e test passando
- [ ] deploy.yml publica imagem Docker no GHCR
- [ ] pr-check.yml bloqueia PR com build quebrado
- [ ] Secrets documentados no README
