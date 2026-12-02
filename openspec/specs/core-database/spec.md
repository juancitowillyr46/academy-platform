# core-database Specification

## Purpose

Esquema del núcleo del modelo (tablas, convenciones y RLS activada) y rol `app_api` con el que la API se conecta a PostgreSQL.

## Requirements

### Requirement: Core tables follow table conventions
La migración inicial SHALL crear las tablas del núcleo (`profiles`, `tenants`, `tenant_members`, `tenant_invitations`, `audit_logs`, `tenant_branding`, `tenant_legal_profiles`) en `snake_case`, con `id uuid`, `created_at`, `updated_at` (salvo `audit_logs`, sin `updated_at`), listas cerradas como `text` + `check` en MAYÚSCULAS e índices únicos de 5.4, con RLS activada y sin políticas (las políticas llegan con HU-00.04).

#### Scenario: [V] La migración inicial se aplica en el contenedor de pruebas
- **WHEN** se aplica la migración inicial sobre el contenedor `supabase/postgres` en CI
- **THEN** existen las siete tablas del núcleo con sus columnas, `check` en MAYÚSCULAS e índices únicos (por ejemplo `tenants.slug` y `(tenant_id, user_id)` en `tenant_members`) y `relrowsecurity = true` en cada una

### Requirement: API connects as app_api
La API SHALL conectarse con el rol `app_api` (`noinherit`, `grant authenticated`, sin `bypassrls`), nunca con `postgres`; las migraciones SHALL ejecutarse con un usuario distinto.

#### Scenario: [Int] La API usa app_api y no salta RLS
- **WHEN** la API abre una conexión con su cadena de conexión
- **THEN** `current_user` es `app_api`, el rol no tiene `rolbypassrls` ni herencia (`rolinherit = false`) es miembro de `authenticated` y un `select` sobre las tablas del núcleo, con el seed cargado, devuelve cero filas por RLS
