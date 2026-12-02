## 1. Pruebas primero

- [ ] 1.1 `[Int]` `DatabaseFixture` (Testcontainers `supabase/postgres`): migración, `database/roles/app_api.sql`, seed
- [ ] 1.2 `[V]` Test que verifica tablas, columnas, `check` MAYÚSCULAS e índices únicos del núcleo tras la migración (criterio 1)
- [ ] 1.3 `[Int]` Test: la conexión de la API es `app_api`, sin `rolbypassrls`, `rolinherit = false`, miembro de `authenticated` (criterio 2)
- [ ] 1.4 `[Int]` Tests de `GET /health/db`: 200 `Healthy` y 503 con la base detenida (criterio 3)
- [ ] 1.5 `[V]` Test que carga el seed dos veces y verifica los casos del criterio 4

## 2. Código

- [ ] 2.1 Paquetes en `Directory.Packages.props` (Npgsql EF, EF Design, Testcontainers.PostgreSql, Mvc.Testing)
- [ ] 2.2 Entidades y configuración EF del núcleo en Tenancy; `AppDbContext` en Shared.Infrastructure
- [ ] 2.3 Migración inicial (`Migrations/` del host) — autorizada
- [ ] 2.4 `database/roles/app_api.sql` y `database/seed/seed_local.sql` (datos ficticios)
- [ ] 2.5 `Configuration/DatabaseConfiguration.cs` + una línea en `Program.cs`; User Secrets (`ConnectionStrings:Default`), sin cadena en `appsettings`
- [ ] 2.6 `GET /health/db`
- [ ] 2.7 `supabase/config.toml` (puertos por defecto)
- [ ] 2.8 Job gitleaks en `.github/workflows/api.yml` (+ `.gitleaks.toml` si hace falta)

## 3. Cierre

- [ ] 3.1 Regenerar `apps/api/openapi/v1.json` (si el endpoint de salud entra en OpenAPI)
- [ ] 3.2 Aplicar impactos en `docs/` (fila "Región de Supabase" en `open-questions.md` si se decide)
- [ ] 3.3 `dotnet build` y `dotnet test` en verde (sin `[E2E]`)
- [ ] 3.4 `openspec validate --strict`
- [ ] 3.5 **Verificación del orquestador:** `supabase start` con puertos por defecto, cargar `seed_local.sql` en 54322, comprobar `GET /health/db` contra Supabase local y el job gitleaks en CI

## 4. Marcado de la historia

- [ ] 4.1 Marcar la historia como Hecha en la tabla de su épica (lo hace el orquestador)
