## Context

HU-00.01 dejó la solución modular. Esta historia añade la base: esquema del núcleo, rol `app_api`, conexión, `/health/db` y seed. Convenciones: `docs/data-model.md` 5.2; seguridad de conexión: `docs/security.md` 4.2; pruebas: `docs/testing.md`. HU-00.06 trabaja en paralelo en el host y en Shared.Infrastructure (enums, Problem Details, JSON): aquí no se toca nada de eso.

## Decisions

### Tablas y migración inicial
- Siete tablas del núcleo según 5.4: `profiles`, `tenants`, `tenant_members`, `tenant_invitations`, `audit_logs`, `tenant_branding`, `tenant_legal_profiles`.
- Todas con `id uuid` (v7 generado en la API; sin default en la base), `created_at`, `updated_at`, `created_by`, `updated_by` (→ `auth.users`); `audit_logs` sin `updated_at`/`updated_by` (inmutable). `tenant_branding` y `tenant_legal_profiles` usan `tenant_id` como PK (1 a 1).
- Listas cerradas como `text` + `check` con códigos UPPER_SNAKE (`tenants.status`, `business_type`, `tenant_members.role`/`status`, `tenant_invitations.role`, `audit_logs.actor_type`/`action`, `tenant_legal_profiles.tax_id_type`/`tax_regime`/`invoicing_provider`). Los `check` van en la configuración de EF; el mapeo C# enum ↔ texto (`UpperSnakeEnumConverter<T>`) es de HU-00.06: aquí las columnas se mapean como `string` y la integración con el convertidor se hace cuando exista (ver dudas).
- Índices únicos: `tenants.slug`, `(tenant_id, user_id)` en `tenant_members`, `tenant_invitations.token_hash`, `tenant_branding.custom_domain` (parcial `where custom_domain is not null`), y `(tenant_id, id)` en `tenants`-hijos que serán padres de FK compuestas (`tenant_members`).
- `tenant_members.person_id` queda como columna `uuid` nula sin FK: `people` llega en EP-02 y la FK compuesta se agrega en su migración.
- La migración ejecuta `alter table ... enable row level security` en las siete tablas, sin políticas (deny-all para `app_api`, que no es propietario). Las políticas y los interceptores son de HU-00.04/00.05.
- Entidades y `IEntityTypeConfiguration` en el módulo Tenancy (`Modules/Tenancy/Persistence/`); `AppDbContext` en `Shared.Infrastructure` no referencia módulos: cada módulo aporta su ensamblado de configuración mediante una extensión de registro (`AddTenancy` llama a un método que agrega el ensamblado a las opciones del contexto). Sin repositorios (6.1).
- La migración vive en el host (`AcademyPlatform.Api/Migrations`) porque es el único proyecto que ve todos los módulos. Se ejecuta con el usuario de migraciones (`postgres`/propietario local, distinto de `app_api`) mediante `dotnet ef database update --connection ...` o el paso de migración del fixture; la API nunca migra al arrancar.

### Rol `app_api`
- `database/roles/app_api.sql` (idempotente): `create role app_api login noinherit nobypassrls nosuperuser nocreatedb nocreaterole`, `grant authenticated to app_api`, `grant usage on schema public`, y `grant select, insert, update on all tables in schema public` (sin `delete`; ver 5.2) más `alter default privileges` para tablas futuras. La contraseña no vive en el script: se pasa como variable (`psql -v`) desde User Secrets/entorno; en pruebas, la del fixture.
- Orden de aplicación (igual que `docs/testing.md`): migraciones → SQL de `database/` → rol → seed.

### Cadena de conexión
- Clave `ConnectionStrings:Default`, **solo** en User Secrets (local), variable de entorno (servidor) o secrets de GitHub (CI). `appsettings*.json` no la contiene.
- Local: `Host=127.0.0.1;Port=54322;Database=postgres;Username=app_api;Password=<secret>;Maximum Pool Size=10`. Nube: pooler de Supabase en *session mode* (puerto 5432 del pooler), nunca *transaction mode* (6543), con `Maximum Pool Size` limitado para respetar el tope del plan. Npgsql: `Npgsql.EntityFrameworkCore.PostgreSQL` y `UseNpgsql`.
- El registro está en `Hosts/AcademyPlatform.Api/Configuration/DatabaseConfiguration.cs` (método `AddDatabase`); `Program.cs` recibe una sola línea nueva. Falta de cadena → fallo claro al arrancar (la validación de configuración general es de HU-00.06).

### Endpoint `GET /health/db`
- Health check de ASP.NET (`AddHealthChecks().AddDbContextCheck<AppDbContext>("db")` o `AddNpgSql`-equivalente con `CanConnectAsync`) mapeado en `/health/db` con respuesta `200 { "status": "Healthy" }` y `503` (`Unhealthy`) si no conecta. No requiere autenticación ni tenant (no es ruta de tenant, sin riesgo B1). Sin detalles internos en la respuesta. Slice: `Hosts/.../Configuration/DatabaseHealth.cs` (infraestructura del host, no un caso de uso de módulo).

### Estructura de `database/` y seed
- `database/roles/app_api.sql`, `database/seed/seed_local.sql`; las carpetas `policies/`, `views/`, `functions/` de `docs/architecture.md` se crean cuando haya contenido.
- Seed idempotente (`insert ... on conflict do nothing`) con uuids fijos ficticios: usuarios en `auth.users` (correos `@test.com`, hash ficticio) y `profiles`; Los Pumas (ACTIVE) con owner Ana y entrenador Diego (STAFF); un miembro `DISABLED`; un usuario sin membresías; un usuario con dos membresías (Los Pumas y otra academia); un tenant `SUSPENDED`. Cada tenant lleva `tenant_branding` y `tenant_legal_profiles` mínimos si sus columnas obligatorias lo exigen. Crece con cada épica.
- El seed lo carga el fixture de pruebas; en local lo carga el orquestador/desarrollador (`psql` contra 54322) tras `supabase start`.

### gitleaks en CI
- Job `secrets` en `api.yml` con `gitleaks/gitleaks-action` (corre en cada PR, historial completo con `fetch-depth: 0`) y `.gitleaks.toml` con allowlist solo para el seed ficticio si hiciera falta. Falla el PR si hay hallazgos.

### Pruebas
- `[Int]` con Testcontainers: `DatabaseFixture` (colección compartida, una vez por corrida) levanta `supabase/postgres`, aplica migración como superusuario, rol `app_api` y seed; la API de prueba (`WebApplicationFactory`) usa la cadena de `app_api`.
- Paquetes nuevos (versión central en `Directory.Packages.props`): Npgsql EF provider, EF Core Design/Tools, Testcontainers.PostgreSql, Microsoft.AspNetCore.Mvc.Testing.

### Región de Supabase (decisión de la pregunta abierta)
**us-east-1** (Estados Unidos, lista de la SIC), aprobada por el Product Owner. El proyecto en la nube todavía no existe: se crea con esa región. La VPS usará la misma.

## Risks / Trade-offs

- Con RLS activada y sin políticas, `app_api` no ve filas hasta HU-00.04; es lo esperado.
- Los `check` se escriben a mano en la configuración: si HU-00.06 define otra convención de convertidor, se ajusta sin cambiar el esquema.
- El puerto 54322 por defecto choca con otro proyecto Supabase local encendido: se documenta `supabase stop` en el otro proyecto (nota de la historia).

## Notas de implementación

- `audit_logs` solo lleva `created_at` (sin `created_by`/`updated_by`): su `user_id` ya identifica al actor y la tabla es inmutable.
- Las FK hacia `auth.users` y el `enable row level security` van como `migrationBuilder.Sql` en la migración (fuera del modelo de EF).
- La cadena se lee de forma diferida (al crear el contexto) para que las pruebas puedan sustituirla; por eso `AddDatabase()` no recibe `IConfiguration`. `Program.cs` suma dos líneas (`AddDatabase`, `MapDatabaseHealth`) y `public partial class Program;` para `WebApplicationFactory`.
- La imagen `supabase/postgres` solo trae el esquema `auth` mínimo (sin `email_confirmed_at` ni `identities`); el seed usa columnas comunes y completa lo demás solo si existe (stack local completo).
- Testcontainers: superusuario `supabase_admin`, migraciones con `postgres`, y comando `-D /etc/postgresql` para que el servidor escuche en todas las interfaces.
- Seed: seis usuarios (Ana, Elena, Diego, Felipe, Gloria, Hugo) y tres academias (Los Pumas, Tigres FC, Los Halcones suspendida).
