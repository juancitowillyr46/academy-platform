# HU-00.02 Base de datos local, núcleo del modelo y seed
MVP · M · Depende de: HU-00.01

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica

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
Spec: openspec/specs/core-database, openspec/specs/database-health, openspec/specs/dev-seed
