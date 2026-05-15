---
id: TASK-078
title: Observabilidade com OpenTelemetry
status: done
agent: backend-dev
priority: low
phase: 13
created: 2026-05-13
updated: 2026-05-13
completedAt: 2026-05-13
---

## Objetivo

Adicionar instrumentação de observabilidade com OpenTelemetry para traces, métricas e logs estruturados.

## Backend

- Instalar: `OpenTelemetry.Extensions.Hosting`, `OpenTelemetry.Instrumentation.AspNetCore`, `OpenTelemetry.Instrumentation.Http`, `OpenTelemetry.Exporter.Console` (dev) / `OpenTelemetry.Exporter.OpenTelemetryProtocol` (prod)
- Configurar em Program.cs: `builder.Services.AddOpenTelemetry()` com traces (AspNetCore, HttpClient, custom spans) e métricas (AspNetCore, custom counters)
- Adicionar `ActivitySource` em serviços críticos: `CrmContactService`, `SalesOrderService`, `WebhookService`
- Logs estruturados: `builder.Logging.AddJsonConsole()` em Production
- Métricas custom: contador de logins, contador de webhooks disparados, contador de contatos criados
- Docker Compose: adicionar Jaeger para visualização de traces em development

## Critérios de aceite

- [ ] Traces de requests HTTP capturados automaticamente
- [ ] Custom spans em CrmContactService e SalesOrderService
- [ ] Métricas custom exportadas
- [ ] Jaeger rodando no docker-compose para development
- [ ] Logs JSON em produção
