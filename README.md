# MenuQR API

Backend REST en **C# (ASP.NET Core 8 + Npgsql + Dapper)** conectado a **PostgreSQL**, con arquitectura por capas y registro de eventos de dominio (`audit_events`).

## Estructura

- `Domain/` — Entidades, excepciones y eventos de dominio.
- `Application/` — DTOs, interfaces y servicios de negocio.
- `Infrastructure/` — Repositorios PostgreSQL (Dapper + transacciones), JWT y despachador de eventos.
- `Presentation/` — Controladores REST y middleware global de excepciones (`ProblemDetails`).
- `Database/` — Scripts SQL de PostgreSQL (`01_schema_postgresql.sql`, `02_views_postgresql.sql`, `03_seed_and_test_queries.sql`) y guía para DBeaver (`GUIA_DBEAVER_POSTGRESQL.md`).

## Cómo ejecutar

1. Ejecuta los scripts de `Database/` en **DBeaver** sobre tu base `menuqr_db`.
2. Configura `ConnectionStrings:Postgres` en `appsettings.json` (o *Manage User Secrets* en Visual Studio).
3. Abre `MenuQr.Api.sln` en Visual Studio y presiona `F5` (o ejecuta `dotnet run`).
   - Health check: `http://localhost:5050/health`
   - Swagger UI: `http://localhost:5050/swagger`
