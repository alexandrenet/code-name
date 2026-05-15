---
id: TASK-007
title: Criar Dockerfiles de produção para os 3 projetos
status: done
agent: infra-dev
priority: medium
created: 2026-05-12
updated: 2026-05-12
session: SESSION-2026-05-12-23-30
---

## Objetivo
Não existem Dockerfiles nos projetos — o docker-compose.yml atual usa imagens pré-buildadas inexistentes. Criar Dockerfiles multi-stage otimizados para produção nos 3 projetos e atualizar o docker-compose para buildar localmente.

## Critérios de aceite
- [x] `src/Triad.Io.Api/Dockerfile` — multi-stage, imagem final baseada em `aspnet:10.0`
- [x] `src/Triad.Io.Web/Dockerfile` — multi-stage, imagem final baseada em `aspnet:10.0`
- [x] `src/Triad.Io.Site/Dockerfile` — multi-stage, imagem final baseada em `aspnet:10.0`
- [x] `docker-compose.yml` atualizado para usar `build:` em vez de `image:` para os 3 serviços
- [x] `docker-compose.yml` inclui serviço MongoDB para ambiente local completo
- [x] `.dockerignore` criado na raiz (excluir bin/, obj/, .git/, secrets)
- [ ] `docker compose up --build` sobe todos os serviços corretamente (validação manual necessária)

## Contexto
- `docker-compose.yml` atual na raiz — revisar e atualizar
- Stack: .NET 10, ASP.NET Core
- API roda na porta 5100 (container interno 8080 → host 5100)
- Web roda na porta 5300 (container interno 8080 → host 5300)
- Site roda na porta 5200 (container interno 8080 → host 5200)
- MongoDB: `host.docker.internal:27017` no docker-compose
- Convenções: `knowledge/conventions/mongodb.md`, `knowledge/infrastructure.md`
- Referência: `docs/infrastructure.md` para padrões de produção

## Log de implementação

**2026-05-12 — infra-dev**

### Arquivos criados/atualizados

1. **`.dockerignore`** (raiz) — reescrito para excluir `bin/`, `obj/`, `.git/`, `.vs/`, `node_modules/`, `*.user`, `.env`, e `appsettings.*.json` (exceto `appsettings.json` e `appsettings.Production.json`).

2. **`src/Triad.Io.Api/Dockerfile`** — reescrito com padrão multi-stage correto:
   - Stage `base`: `aspnet:10.0`, porta 8080, `ASPNETCORE_URLS`
   - Stage `build`: `sdk:10.0`, copia `.csproj` de Api e Domain, executa `dotnet restore`, copia tudo e publica com `-c Release --no-restore`
   - Stage `final`: herda de `base`, copia publish, define entrypoint

3. **`src/Triad.Io.Web/Dockerfile`** — mesmo padrão que Api, adaptado para `Triad.Io.Web` (depende de Domain)

4. **`src/Triad.Io.Site/Dockerfile`** — mesmo padrão que Api, adaptado para `Triad.Io.Site` (depende de Domain)

5. **`docker-compose.yml`** — reescrito com:
   - Serviço `mongo` (mongo:7) com volume persistente `mongo_data` e rede `triad-net`
   - Todos os serviços usam `build: context: .` com `dockerfile:` apontando para cada Dockerfile
   - Secrets (`Jwt__SigningKey`, `AiProviders__Gemini__ApiKey`) via `${VAR}` — nunca hardcoded
   - Rede `triad-net` (bridge) compartilhada por todos os serviços
   - `api` e `web` com `depends_on` corretos; MongoDB referenciado como `mongodb://mongo:27017`
   - Preservadas configurações existentes: `container_name`, `restart: unless-stopped`, variáveis de negócio

6. **`.env.example`** (raiz) — template com todas as variáveis de ambiente necessárias (JWT, AI providers, SMTP)

### Decisões técnicas
- Mantido `container_name` e `restart: unless-stopped` do compose original (boas práticas para dev)
- `WebApp__BaseUrl` do serviço `site` original removido — não estava no spec e o serviço não depende de outros internamente
- `docker compose config` não pôde ser executado (sem permissão de shell no agente); validação manual recomendada

## Revisão

**Data:** 2026-05-12
**Revisor:** @reviewer
**Resultado:** APROVADO com ressalvas

### Itens aprovados

- **Multi-stage build correto:** todos os três Dockerfiles usam o padrão `base → build → final` com `aspnet:10.0` na imagem final e `sdk:10.0` apenas no stage de build. Imagens base oficiais da Microsoft.
- **Sem secrets hardcoded nos Dockerfiles:** nenhuma chave, senha ou segredo presente nas imagens.
- **docker-compose.yml:** secrets (`Jwt__SigningKey`, `AiProviders__Gemini__ApiKey`) injetados exclusivamente via `${VAR}` — nunca hardcoded no arquivo.
- **`.env.example`:** template completo com todas as variáveis necessárias, sem valores reais.
- **`.dockerignore`:** exclui `bin/`, `obj/`, `.git/`, `.vs/`, `node_modules/`, `*.user`, `.env`. A exclusão de `appsettings.*.json` com exceção de `appsettings.json` e `appsettings.Production.json` está tecnicamente correta para o fluxo de configuração por ambiente.
- **Serviço MongoDB** com volume persistente `mongo_data` e rede `triad-net` — correto.
- **`depends_on`** configurado corretamente (`api` depende de `mongo`; `web` depende de `api`).
- **MongoDB referenciado como `mongodb://mongo:27017`** internamente — correto para DNS da rede Docker.
- **Portas mapeadas corretamente:** api 5100:8080, site 5200:8080, web 5300:8080.
- **`restart: unless-stopped`** aplicado a todos os serviços.

### Ressalvas (não-bloqueadores)

#### 1. `ASPNETCORE_ENVIRONMENT=Development` em docker-compose.yml
Todos os serviços estão com `ASPNETCORE_ENVIRONMENT=Development`. Para um compose de produção isso seria incorreto, mas como o compose atual serve para ambiente local/dev, é aceitável. Recomendado adicionar um comentário no arquivo ou criar um `docker-compose.prod.yml` separado quando chegar o momento de produção real.

#### 2. `.dockerignore` exclui `appsettings.*.json` mas o `appsettings.json` base contém secrets reais
Relacionado ao bloqueador da TASK-005: o `appsettings.json` com chaves de API reais passaria para dentro da imagem Docker no stage `build` (via `COPY . .`). O `.dockerignore` exclui `appsettings.*.json` (wildcards com ponto no meio), mas `appsettings.json` não é excluído e tem o `!**/appsettings.json` explicitamente mantido. Após a correção da TASK-005 (remoção das chaves do `appsettings.json`), este ponto deixa de ser problema.

#### 3. `AiProviders__OpenAi__ApiKey` não está no docker-compose.yml
O `.env.example` inclui `AiProviders__OpenAi__ApiKey`, mas o `docker-compose.yml` não injeta esta variável no serviço `api`. Se OpenAI for habilitado no futuro, será necessário adicionar a variável manualmente. Baixo impacto no estado atual (OpenAI está desabilitado), mas vale registrar.

### Ação necessária

Nenhuma correção bloqueante nesta task. As ressalvas #2 e #3 têm dependência da correção da TASK-005 (secrets em appsettings.json) e de evolução futura, respectivamente. TASK-007 pode ser considerada entregue após a resolução da TASK-005.
