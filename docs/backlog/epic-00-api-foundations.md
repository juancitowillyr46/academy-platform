# EP-00 — Fundaciones técnicas (API)

**Estado:** Pendiente · **Prioridad:** MVP · **Esfuerzo:** 8 M (+ HU-00.08, HU-00.09)

**Descripción**
Dejar lista la base técnica, segura y verificable, para construir las funcionalidades.
- **Incluye:** solución modular, base de datos local con seed, autenticación, contexto del tenant, RLS, convenciones, Scalar, auditoría y borrado lógico, suite de aislamiento.
- **No incluye:** worker separado. El despliegue (HU-00.08) se hace después de EP-06.

**Criterios de aceptación**
- Un token de Supabase local permite llamar a un endpoint protegido desde Scalar.
- Las cinco barreras (B1 a B5) tienen al menos una prueba automática que pasa.
- CI ejecuta build, pruebas, escáner de secretos y verificación del OpenAPI en cada PR.
- Todo cambio queda con quién y cuándo (`created_by`, `updated_by`, `audit_logs`), y nada se borra físicamente por error.

**Contrato de la épica**

| Método | Ruta | Propósito |
|---|---|---|
| GET | `/health/db` | Estado de la base de datos |
| GET | `/dev/me` | Claims del token (solo Development) |
| GET | `/openapi/v1.json` · `/scalar` | Documentación (no en Production) |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| HU-00.01 | Repositorio y solución con estructura modular | MVP | M | — | Pendiente |
| HU-00.02 | Base de datos local, núcleo del modelo y seed | MVP | M | HU-00.01 | Pendiente |
| HU-00.03 | Autenticación con Supabase (B2) | MVP | M | HU-00.02 | Pendiente |
| HU-00.04 | Contexto del tenant y filtro global (B3, B4) | MVP | M | HU-00.03 | Pendiente |
| HU-00.05 | Seguridad en la base: RLS (B1, B5) | MVP | M | HU-00.04 | Pendiente |
| HU-00.06 | Convenciones transversales de datos y API | MVP | M | HU-00.01 | Pendiente |
| HU-00.07 | Documentación interactiva y contrato versionado | MVP | M | HU-00.06 | Pendiente |
| HU-00.10 | Auditoría y borrado lógico | MVP | M | HU-00.05, HU-00.06 | Pendiente |
| HU-00.08 | Despliegue del piloto en VPS Hostinger + Dokploy | MVP | M | EP-06 | Pendiente |
| HU-00.09 | Suite de aislamiento completa | MVP | M | EP-06 | Pendiente |

## HU-00.01 Repositorio y solución con estructura modular
MVP · M · Depende de: — · Pendiente

**Descripción:** crear la solución .NET 10 con la estructura de módulos y sus reglas de dependencia, para que el código crezca ordenado desde el primer commit.

**Criterios de aceptación**
1. `[V]` Dado el repositorio clonado, cuando ejecuto `dotnet build`, entonces compila sin errores ni advertencias (`TreatWarningsAsErrors`).
2. `[Arq]` Dadas las reglas de dependencia (ningún módulo referencia el núcleo de otro ni `Providers.Supabase`; `Shared.Kernel` no referencia a nadie; solo los hosts referencian todo), cuando un cambio viola una, entonces el test falla indicando la dependencia prohibida.
3. `[M]` Existen los proyectos de la [sección 3.4](../architecture.md#34-estructura-del-proyecto-monorepo), `Directory.Packages.props`, `Directory.Build.props`, `CLAUDE.md`, `.editorconfig`, `README.md` y la documentación de `docs/`.
4. `[V]` CI (`api.yml`) ejecuta build y pruebas en cada PR.
5. `[V]` Dado un cambio que no respeta `.editorconfig` o los analizadores, cuando corre CI, entonces falla `dotnet build` (`EnforceCodeStyleInBuild`) o `dotnet format --verify-no-changes`.

**Contrato:** —
**Notas técnicas:** solución `apps/api/AcademyPlatform.slnx`; .NET 10, nullable activado. Reglas de diseño y estilo en [6.1](../conventions.md#61-código-net).
**Impacto en arquitectura:** crea la estructura de la sección 3.4.
**Impacto en documentación:** —

## HU-00.02 Base de datos local, núcleo del modelo y seed
MVP · M · Depende de: HU-00.01 · Pendiente

**Descripción:** tener Supabase local funcionando, la API conectada con un rol propio y datos ficticios de desarrollo, para desarrollar y probar sin tocar datos reales.

**Criterios de aceptación**
1. `[V]` Dada la migración inicial, cuando se aplica en CI sobre el contenedor de pruebas, entonces crea las tablas del núcleo con `snake_case`, `id uuid`, `created_at`, `updated_at`, `check` en MAYÚSCULAS e índices únicos.
2. `[Int]` Dado el rol `app_api` (`noinherit`, `grant authenticated`, sin `bypassrls`), cuando la API se conecta, entonces lo hace con ese rol y no puede saltarse RLS.
3. `[Int]` Dada la base disponible, cuando llamo `GET /health/db`, entonces responde 200.
4. `[V]` Dado el seed de desarrollo, cuando se carga, entonces incluye: Los Pumas con su owner y un entrenador, un miembro deshabilitado, un usuario sin academia, un usuario en dos academias y un tenant suspendido. Crece con cada épica.
5. `[V]` Dado el repositorio, cuando corre gitleaks en CI, entonces no hay secretos (la conexión vive en User Secrets).

**Contrato:** `GET /health/db` → 200 `{ status: "Healthy" }` · 503 si la base no responde.
**Notas técnicas:** `supabase start` (Postgres 54322, Auth 54321, Studio 54323, Mailpit 54324). Se usan los puertos por defecto: si otro proyecto de Supabase local está encendido, se detiene antes con `supabase stop` en su carpeta (sus datos se conservan); migraciones con un usuario distinto al de ejecución; pooler en *session mode* con `Maximum Pool Size` limitado. El seed usa solo datos ficticios.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

## HU-00.03 Autenticación con Supabase (barrera B2)
MVP · M · Depende de: HU-00.02 · Pendiente

**Descripción:** aceptar solo tokens válidos de Supabase, para que nadie pueda hacerse pasar por otro usuario.

**Criterios de aceptación**
1. `[Int]` Dado un endpoint protegido, cuando llamo sin token, con el token alterado, vencido o de otro emisor, entonces responde 401 `UNAUTHENTICATED`.
2. `[E2E]` Dado un token real de Supabase Auth local, cuando llamo `GET /dev/me`, entonces devuelve `sub`, `role`, `aud`, `iss`, `exp`.
3. `[Int]` Dado el entorno Production, cuando pido `/dev/me`, entonces responde 404.
4. `[M]` `ICurrentUser` es la única forma en que los módulos conocen al usuario; la configuración JWT vive en `Providers.Supabase`.

**Contrato:** `GET /dev/me` → 200 `{ sub, role, aud, iss, exp }` · 401 `UNAUTHENTICATED`.
**Notas técnicas:** `JwtBearer` valida firma, emisor, audiencia y expiración; `MapInboundClaims = false`.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

## HU-00.04 Contexto del tenant y filtro global (barreras B3 y B4)
MVP · M · Depende de: HU-00.03 · Pendiente

**Descripción:** que cada petición trabaje solo con la academia validada, para que ningún usuario vea ni modifique datos de otra.

**Criterios de aceptación**
1. `[Int]` Dado un `tenantId` en la ruta: miembro ACTIVE de tenant ACTIVE → continúa; no miembro, miembro DISABLED o tenant inexistente → 404 `RESOURCE_NOT_FOUND` (indistinguibles); tenant SUSPENDED → 403 `TENANT_SUSPENDED`.
2. `[Int]` Dadas dos academias con datos, cuando un miembro de A lista o pide por id un registro de B, entonces solo recibe filas de A y 404 para B.
3. `[Int]` Dado un request manipulado con un campo `tenantId` de otra academia, cuando creo un registro, entonces el campo se ignora y el registro queda en la academia de la ruta.
4. `[Unit]` Dado el interceptor de `SaveChanges`, cuando se crea una entidad, entonces asigna `TenantId` desde `ITenantContext`; si `TenantId` cambia al modificar, lanza error.

**Contrato:** regla para todos los endpoints de academia: `/api/v1/tenants/{tenantId}/...`; los requests no tienen `tenantId`.
**Notas técnicas:** `IgnoreQueryFilters()` solo en el filtro de membresía.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

## HU-00.05 Seguridad en la base: RLS (barreras B1 y B5)
MVP · M · Depende de: HU-00.04 · Pendiente

**Descripción:** que la base de datos proteja los datos aunque la aplicación falle, para tener defensa en profundidad.

**Criterios de aceptación**
1. `[Int]` Dadas las tablas de `public`, cuando consulto `pg_tables.rowsecurity`, entonces todas tienen RLS activo.
2. `[E2E]` Dada la *anon key* pública, cuando llamo `GET /rest/v1/tenants`, entonces no devuelve filas.
3. `[Int]` Dado un miembro de A, cuando una consulta usa `IgnoreQueryFilters()` para leer datos de B, entonces Postgres no devuelve filas. **Prueba más importante de la épica.**
4. `[Int]` Dado un STAFF, cuando intenta un `delete` reservado a OWNER o ADMIN, entonces no se borra ninguna fila.
5. `[Int]` Dados dos requests seguidos de usuarios distintos sobre el mismo pool, entonces no comparten usuario ni tenant.

**Contrato:** —
**Notas técnicas:** `is_member` y `has_role` con `security definer`, `stable`, `set search_path = public`, `(select auth.uid())` y `app.tenant_id`; políticas por operación con `with check`; todo en `database/` y aplicado con migraciones.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

## HU-00.06 Convenciones transversales de datos y API
MVP · M · Depende de: HU-00.01 · Pendiente

**Descripción:** aplicar las convenciones de forma automática, para que todas las funcionalidades respondan igual sin repetir código.

**Criterios de aceptación**
1. `[Unit]` Dado `UpperSnakeEnumConverter<T>`, cuando convierte, entonces funciona en ambos sentidos (`PastDue` ↔ `PAST_DUE`), con enums opcionales, y un valor desconocido da un error claro.
2. `[Int]` Dado cada enum, entonces sus valores coinciden con el `check` de su columna.
3. `[Int]` Dado un error (datos inválidos, ruta inexistente, método no permitido, excepción), entonces la respuesta es Problem Details con `code` y `traceId`, sin stack trace ni SQL.
4. `[Int]` Dada una respuesta, entonces el JSON usa camelCase, enums en MAYÚSCULAS, fechas ISO 8601 e ids como texto.
5. `[Unit]` Dada una sección de configuración obligatoria faltante, cuando arranca la API, entonces falla indicando cuál.

**Contrato:** formato común de errores (Problem Details, [6.2](../conventions.md#62-api-rest)) y de listas paginadas (`items`, `page`, `pageSize`, `totalCount`, `totalPages`; `pageSize` máximo 100).
**Notas técnicas:** un único método `ToProblem` traduce `Result` → Problem Details. Validación con FluentValidation: un filtro de endpoint común ejecuta el validador del slice y responde 400 `VALIDATION_ERROR` con `errors` por campo ([6.1](../conventions.md#61-código-net)).
**Impacto en arquitectura:** —
**Impacto en documentación:** —

## HU-00.07 Documentación interactiva y contrato versionado
MVP · M · Depende de: HU-00.06 · Pendiente

**Descripción:** probar la API desde Scalar con un token de Supabase y tener el contrato OpenAPI versionado, para verificar endpoints y revisar cada cambio de contrato en el PR.

**Criterios de aceptación**
1. `[Int]` Dado Production, cuando pido `/scalar` o `/openapi/v1.json`, entonces responde 404.
2. `[Int]` Dado el documento OpenAPI, entonces declara el esquema Bearer, lo aplica a los endpoints protegidos y muestra `tenantId` en las rutas de academia.
3. `[V]` Dado un cambio de endpoint sin regenerar `apps/api/openapi/v1.json`, cuando corre CI, entonces falla indicando que el contrato cambió.
4. `[M]` En Development, un token pegado en Scalar se envía como `Authorization: Bearer …`; los errores documentados usan Problem Details.

**Contrato:** `GET /openapi/v1.json` · `GET /scalar` (solo Development).
**Notas técnicas:** el OpenAPI se genera desde el código (Minimal APIs); no se escribe a mano.
**Impacto en arquitectura:** —
**Impacto en documentación:** [6.2](../conventions.md#62-api-rest) (contrato versionado).

## HU-00.10 Auditoría y borrado lógico
MVP · M · Depende de: HU-00.05, HU-00.06 · Pendiente

**Descripción:** registrar automáticamente quién crea, modifica y borra cada registro, y aplicar el borrado lógico de forma uniforme, para tener trazabilidad sin código repetido en cada funcionalidad.

**Criterios de aceptación**
1. `[Int]` Dado un usuario que crea y luego modifica un registro, entonces `created_by`, `updated_by`, `created_at` y `updated_at` quedan con su usuario y la hora, sin que el código de la funcionalidad los asigne.
2. `[Int]` Dado un alta, un cambio o un borrado en una tabla del tenant, entonces `audit_logs` registra la acción, la tabla, el id y los campos antes y después; cuando actúa el worker, `actor_type = SYSTEM`.
3. `[Int]` Dado un `Remove()` sobre una entidad con borrado lógico, entonces se guardan `deleted_at` y `deleted_by`, la fila sigue en la base y deja de aparecer en listas y búsquedas por id (404).
4. `[Int]` Dada una consulta que apaga solo el filtro `SoftDelete`, entonces ve los borrados de su academia y nunca los de otra (el filtro `Tenant` sigue activo).
5. `[Int]` Dado un `DELETE` físico ejecutado con `app_api` sobre una tabla con borrado lógico, financiera o legal, entonces Postgres lo rechaza.

**Contrato:** regla para todos los endpoints `DELETE` de catálogos: 204 y borrado lógico; el recurso borrado responde 404; en uso → 409 `*_IN_USE`.
**Notas técnicas:** interfaces `IAuditable` y `ISoftDeletable`; filtros con nombre de EF Core 10 (`Tenant`, `SoftDelete`); `revoke delete` en la migración; índices únicos parciales `where deleted_at is null`.
**Impacto en arquitectura:** ADR 0023; cambia el interceptor de HU-00.04 (ahora también audita) y las migraciones de todas las tablas.
**Impacto en documentación:** [5.2](../data-model.md#52-convenciones-de-tablas), [5.4](../data-model.md#54-diccionario-de-datos) (columnas comunes), 5.5.

**Pruebas de HU-00.01 a HU-00.07 y HU-00.10:** 3 `[Unit]` · 1 `[Arq]` · 21 `[Int]` · 2 `[E2E]` = 27.

## HU-00.08 Despliegue del piloto
MVP · M · Depende de: EP-06 · Pendiente — *por refinar*

**Descripción:** publicar la API en una VPS de Hostinger con Dokploy, siempre encendida (Hangfire corre los jobs) y en la región de Supabase, con HTTPS y variables de entorno, para que la app móvil la use en el piloto. La VPS se contrata al llegar a esta historia.

## HU-00.09 Suite de aislamiento completa
MVP · M · Depende de: EP-06 · Pendiente

**Descripción:** confirmar que ningún módulo deja ver ni modificar datos de otra academia, antes del piloto.

**Criterios de aceptación**
1. `[Int]` Dadas dos academias con datos en todos los módulos, cuando un miembro de A intenta leer, crear, modificar o anular datos de B en cada endpoint, entonces recibe 404 y nada cambia.
2. `[M]` Cada endpoint del OpenAPI con `tenantId` tiene al menos un caso en la suite.

**Contrato:** —
**Impacto en arquitectura:** —
**Impacto en documentación:** —
