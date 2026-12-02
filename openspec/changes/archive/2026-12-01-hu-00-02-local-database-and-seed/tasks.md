## 1. Pruebas primero

- [x] 1.1 `[Int]` `DatabaseFixture` (Testcontainers `supabase/postgres`): migración, `database/roles/app_api.sql`, seed
- [x] 1.2 `[V]` Test que verifica tablas, columnas, `check` MAYÚSCULAS e índices únicos del núcleo tras la migración (criterio 1)
- [x] 1.3 `[Int]` Test: la conexión de la API es `app_api`, sin `rolbypassrls`, `rolinherit = false`, miembro de `authenticated`, y no ve filas por RLS (criterio 2)
- [x] 1.4 `[Int]` Tests de `GET /health/db`: 200 `Healthy` y 503 con la base detenida (criterio 3)
- [x] 1.5 `[V]` Test que carga el seed dos veces y verifica los casos del criterio 4

## 2. Código

- [x] 2.1 Paquetes en `Directory.Packages.props` (Npgsql EF, EF Design, Testcontainers.PostgreSql, Mvc.Testing)
- [x] 2.2 Entidades y configuración EF del núcleo en Tenancy; `AppDbContext` en Shared.Infrastructure
- [x] 2.3 Migración inicial (`Migrations/` del host) — autorizada; activa RLS en las 7 tablas sin políticas
- [x] 2.4 `database/roles/app_api.sql` y `database/seed/seed_local.sql` (datos ficticios)
- [x] 2.5 `Configuration/DatabaseConfiguration.cs` + una línea en `Program.cs`; User Secrets (`ConnectionStrings:Default`), sin cadena en `appsettings`
- [x] 2.6 `GET /health/db`
- [x] 2.7 `supabase/config.toml` (puertos por defecto)
- [x] 2.8 Job gitleaks en `.github/workflows/api.yml` (+ `.gitleaks.toml` si hace falta)

## 3. Cierre

- [x] 3.1 No hay documento OpenAPI en el repositorio todavía (lo genera una historia posterior); `/health/db` es infraestructura del host y no entra en v1
- [x] 3.2 Aplicar impactos en `docs/` (fila "Región de Supabase" en `open-questions.md` si se decide)
- [x] 3.3 `dotnet build` y `dotnet test` en verde (sin `[E2E]`)
- [x] 3.4 `openspec validate --strict`
- [x] 3.5 **Verificación del orquestador:** `supabase start` con puertos por defecto, cargar `seed_local.sql` en 54322, comprobar `GET /health/db` contra Supabase local y el job gitleaks en CI

## 4. Marcado de la historia

- [x] 4.1 Marcar la historia como Hecha en la tabla de su épica (lo hace el orquestador)
