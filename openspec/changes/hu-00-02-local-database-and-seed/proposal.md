Historia: [HU-00.02](../../../docs/backlog/epic-00-api-foundations/hu-00-02-local-database-and-seed.md)

## Why

Hay que tener Supabase local funcionando, la API conectada con un rol propio (`app_api`) y datos ficticios de desarrollo, para desarrollar y probar sin tocar datos reales. Es la base de HU-00.03 en adelante (autenticación, tenants, RLS).

## What Changes

- Migración inicial de EF Core con las tablas del núcleo: `profiles`, `tenants`, `tenant_members`, `tenant_invitations`, `audit_logs`, `tenant_branding`, `tenant_legal_profiles` (según 5.4 de `docs/data-model.md`).
- Directorio `database/` con el script del rol `app_api` y el seed de desarrollo `database/seed/seed_local.sql` (solo datos ficticios).
- `supabase/config.toml` para Supabase local con los puertos por defecto.
- Conexión de la API a PostgreSQL con `app_api` (cadena en User Secrets, pooler en *session mode*, `Maximum Pool Size` limitado) y `AppDbContext` mínimo.
- Endpoint `GET /health/db`.
- Fixture de Testcontainers (imagen `supabase/postgres`) que aplica migraciones, SQL de `database/` y el rol `app_api`.
- gitleaks en CI (`api.yml`).
- Se decide la pregunta abierta "Región de Supabase" (ver `design.md`).

## Capabilities

### New Capabilities
- `core-database`: esquema del núcleo, convenciones de tablas y rol `app_api` sin `bypassrls`.
- `database-health`: `GET /health/db`.
- `dev-seed`: datos ficticios de desarrollo.

### Modified Capabilities
- `ci-pipeline`: se agrega el escaneo de secretos con gitleaks (requisito nuevo).

## Impact

- Módulos: Tenancy (entidades y configuración del núcleo), Shared.Infrastructure (`AppDbContext`, registro de la base), host `AcademyPlatform.Api` (extensión de configuración y una línea en `Program.cs`).
- Tablas: las 7 del núcleo (sin RLS ni políticas: llegan con HU-00.04).
- Docs: la historia declara "Impacto en arquitectura / documentación: —". Si se decide la región de Supabase, se actualiza `docs/open-questions.md` (fila resuelta).
- Fuera de alcance: RLS y políticas, interceptores de `SaveChanges`, autenticación, convertidor de enums, Problem Details y JSON (HU-00.06).
