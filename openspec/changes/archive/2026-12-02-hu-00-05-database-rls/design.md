## Context

main ya tiene B3 (`TenantRouteFilter` + `resolve_tenant_access`) y B4 (filtro `Tenant`, interceptor, `TenantId` como token de concurrencia). Las siete tablas del núcleo (`profiles`, `tenants`, `tenant_members`, `tenant_invitations`, `audit_logs`, `tenant_branding`, `tenant_legal_profiles`) tienen RLS sin políticas. `app_api` es `noinherit`, miembro de `authenticated`, sin `bypassrls`, con `select, insert, update` (sin `delete`). Contrato HTTP: ninguno (sin endpoints).

## Decisions

### D1. Cómo llegan usuario y academia a la base (decisión clave)
Las políticas leen `auth.uid()` (que lee `request.jwt.claims`) y `current_setting('app.tenant_id', true)`. Hay que fijarlos en la conexión que ejecuta cada comando. Riesgo: con pooler en *session mode* (y con el pool de Npgsql) la conexión física se reutiliza; un valor de sesión (`set_config(..., false)`) de la petición 1 quedaría pegado en la petición 2 y ésta actuaría con el usuario o la academia equivocados.

**Opción recomendada A: `DbConnectionInterceptor`** (`Shared.Infrastructure/Persistence/RlsSessionInterceptor`). En `ConnectionOpenedAsync` ejecuta una sola sentencia con parámetros: `select set_config('request.jwt.claims', @claims, false), set_config('app.tenant_id', @tenant, false)`, donde `@claims = {"sub":"<userId>","role":"authenticated"}` se construye desde `ICurrentUser` (el `sub` validado en B2, nunca el token crudo) y `@tenant` sale de `ITenantContext` (vacío si aún no hay). En `ConnectionClosingAsync` los pone en `''` antes de que la conexión vuelva al pool (y Npgsql ejecuta además `DISCARD ALL` al devolverla). Como EF abre y cierra la conexión por comando (o por transacción), cada apertura vuelve a leer los valores actuales: el primer comando (`resolve_tenant_access`) lleva solo el usuario y los siguientes ya llevan la academia, sin código extra en el filtro. Fallar cerrado: sin usuario o sin academia, las políticas devuelven cero filas.
- Riesgo residual: un comando que se salte el interceptor (otra conexión abierta a mano con `NpgsqlDataSource`) no llevaría contexto; queda cubierto por la regla fallar-cerrado y la prueba del criterio 5. Coste: un viaje extra por apertura (aceptable en el MVP; optimizable manteniendo la conexión abierta por petición).

Alternativas descartadas:
- **B. Transacción por petición con `set_config(..., true)` / `SET LOCAL`:** no puede quedar pegado por construcción y sirve con *transaction mode*, pero envuelve todas las lecturas en una transacción larga (bloqueos, conexión retenida durante todo el handler).
- **C. Prefijar cada comando con un `DbCommandInterceptor`:** también seguro, pero reescribe el SQL de EF y duplica el coste por comando.
- **D. Valores de sesión sin reset:** descartado, es el riesgo descrito.

### D2. Rol de ejecución: sin `set role authenticated` (DUDA para el PO)
`docs/security.md` 4.1 B5 dice que el interceptor hace `set role authenticated`. Como `app_api` es `noinherit`, las políticas `to authenticated` no se le aplicarían sin ese `set role`, y con él `app_api` actúa con los permisos de `authenticated`, que en Supabase tiene por defecto `delete` y más (se pierde el mínimo privilegio de `app_api`, p. ej. la ausencia de `delete`). **Recomendación:** no cambiar de rol; políticas `to app_api` (las tablas ya tienen grants mínimos y las llamadas REST de `authenticated`/`anon` no encuentran ninguna política: B1 más estricta). Se corrige el texto de 4.1 B5 (impacto en docs). Alternativa: `set role authenticated` y políticas `to authenticated`, con grants revisados.

### D3. Funciones y políticas (todo en `database/`, aplicado por una migración EF)
- `database/functions/is_member.sql`: `public.is_member(p_tenant_id uuid) returns boolean`: existe `tenant_members` con `user_id = (select auth.uid())`, `tenant_id = p_tenant_id`, `status = 'ACTIVE'`. `public.has_role(p_tenant_id uuid, p_roles text[])` igual con `role = any(p_roles)`. `security definer`, `stable`, `set search_path = ''`, referencias `public.*`/`auth.uid()`. `revoke all ... from public, anon, authenticated`; `grant execute to app_api`. Sin tomar usuario como parámetro.
- Predicado base (política de datos de academia): `tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.is_member(tenant_id)`. `current_setting(..., true)` y `nullif` hacen que la ausencia dé `null` (cero filas).
- Por tabla, una política por operación (`create policy ... to app_api`, precedida de `drop policy if exists`, un archivo en `database/policies/`):
  - `tenants`: `select` con `id` = academia de la ruta y `is_member(id)`; `update` solo OWNER/ADMIN (`using` + `with check`); sin `insert`/`delete` (alta por `create_tenant`, HU-01.01).
  - `tenant_members`: `select` miembros de la academia de la ruta; `insert`/`update` OWNER/ADMIN; sin `delete` (se desactiva).
  - `tenant_invitations`: `select`/`insert`/`update` OWNER/ADMIN; `delete` OWNER/ADMIN (política presente, ver D4).
  - `audit_logs`: `select` OWNER/ADMIN; `insert` cualquier miembro de la ruta; sin `update`/`delete` (inmutable).
  - `tenant_branding`, `tenant_legal_profiles`: `select` miembros; `insert`/`update` OWNER/ADMIN.
  - `profiles`: `select`/`update` solo la propia fila (`id = (select auth.uid())`); no depende de `app.tenant_id`.
- `update` y `delete`: `using (tenant_id = <app.tenant_id> and has_role(...))` y `with check` equivalente (segunda barrera si una entidad se arma a mano o hay SQL directo).
- `resolve_tenant_access(p_tenant_id uuid)`: `security definer`, `search_path = ''`, usa `(select auth.uid())`. Cambio de firma: la migración hace `drop function if exists public.resolve_tenant_access(uuid, uuid)` y crea la nueva; `database/roles/app_api.sql` actualiza el `grant`. El archivo `database/functions/resolve_tenant_access.sql` queda con la nueva firma (la migración antigua `AddResolveTenantAccess` la instala igual y la nueva es idempotente). `TenantRouteFilter` deja de pasar `userId` (sigue exigiendo `ICurrentUser.UserId` no nulo).

### D4. `delete` y el criterio 4 (DUDA para el PO)
`app_api` no tiene `delete`, y las tablas del núcleo no se borran (salvo, quizá, invitaciones). Para probar "STAFF no borra lo reservado a OWNER/ADMIN" la política de `delete` de `tenant_invitations` (OWNER/ADMIN) existe, y la prueba `[Int]` otorga `delete` a `app_api` solo en el fixture (conectada como propietaria), sin cambiar `database/roles/app_api.sql`. **Recomendación:** mantener `app_api` sin `delete` en producción y probar la política con ese grant temporal.

### D5. Migración y empaquetado
Una migración `AddRlsPolicies` (con `[DbContext]`/`[Migration]` manuales como `AddResolveTenantAccess`) ejecuta los `.sql` embebidos (`EmbeddedResource` en el csproj del host, mismo mecanismo): funciones → políticas. `Down` borra políticas y funciones nuevas y restaura la función antigua. Sin cambios de modelo: snapshot intacto.

## Tests de aislamiento previstos (para el revisor)
Mapean a sus comprobaciones: (1) RLS activo en todo `public`; (2) cero filas sin claims o sin `app.tenant_id`; (3) `IgnoreQueryFilters()` de A no ve B; (4) persona en A y B escribe con la ruta de A solo en A; (5) `update`/`delete` con `using` sobre fila de B no afectan filas; (6) STAFF/VIEWER no hacen lo reservado a OWNER/ADMIN y DISABLED no pasa; (7) sin fugas entre peticiones del mismo pool (pool de tamaño 1); (8) funciones con `search_path = ''` y `execute` solo para `app_api` (consulta a `pg_proc.proconfig` y `has_function_privilege`).

## Risks / Trade-offs
- Un viaje extra por apertura de conexión (D1).
- Cada tabla nueva de HUs futuras debe traer sus políticas con `database/policies/`; sin ellas devuelve cero filas (falla cerrado).
