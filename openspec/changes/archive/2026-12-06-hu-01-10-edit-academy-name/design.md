## Contrato

**`GET /api/v1/tenants/{tenantId}`** (OWNER, ADMIN)
- 200 `{ id, name, slug, timezone, currency }` (`GetTenantResponse`).
- Errores: 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND`.

**`PATCH /api/v1/tenants/{tenantId}`** (OWNER)
- Petición `RenameTenantRequest { name }`, sin `tenantId`.
- 200 `{ id, name }` (`RenameTenantResponse`).
- Errores: 400 `VALIDATION_ERROR` (`name`) · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND`.

Otra academia, una suspendida y el rol los resuelven el filtro de la ruta (`TenantRouteFilter`) y `RequireTenantRole`, como en las demás rutas.

## Archivos

- `Modules/Tenancy/.../Features/GetTenant/`: endpoint y handler; lee `Set<Tenant>()` por el `TenantId` del contexto.
- `Modules/Tenancy/.../Features/RenameTenant/`: endpoint, request, validator (FluentValidation sobre el nombre recortado: no vacío, ≤ 100), handler y response. El handler recorta, carga la academia, y solo guarda si el nombre cambió.
- `database/policies/tenants.sql`: `tenants_update` para `app_api`, `using` y `with check` con `id = app.tenant_id and public.has_role(id, array['OWNER'])`.
- `database/roles/app_api.sql`: después del grant general, `revoke update on public.tenants from app_api;` y `grant update (name, updated_at, updated_by) on public.tenants to app_api;`. Se repite ahí porque ese archivo corre después de las migraciones con el grant general, como el `revoke` de `audit_logs`.
- Migración `AddTenantRename`: aplica la política y los dos permisos, y deja `tenant_branding.display_name` sin `not null` (`TenantBranding.DisplayName` pasa a `string?`).
- `database/seed/seed_local.sql`: la marca de las academias de prueba sin `display_name`.
- `Shared.Infrastructure/Persistence/AuditSaveChangesInterceptor.cs`: ver abajo.
- Móvil: `app/(app)/academy/details.tsx`, la pantalla en `src/features/academy/` con `FormScreen` y la fila «Datos de la academia» en la pestaña.

## Decisiones

- **Historial de `tenants`.** El interceptor registra hoy solo las entidades `ITenantEntity`. `Tenant` no puede serlo: tendría el filtro del tenant y el interceptor del tenant le asignaría `TenantId`. Se amplía la condición: una fila de la tabla `tenants` también se registra, con `TenantId` = su propio `id`. No agrega interfaz ni clase (6.1); la condición nombra la tabla porque `Shared.Infrastructure` no ve `Tenant`. Hoy ningún código cambia `tenants` con EF (`create_tenant` es una función de la base), así que solo afecta a esta historia. La política `audit_logs_insert` ya lo permite: `tenant_id` es la academia de la ruta y el autor es miembro.
- **Mismo nombre.** Si el nombre recortado es igual, el handler no llama a `SaveChanges`: responde 200 sin historial ni `updated_at` nuevo.
- **Cambios simultáneos.** Gana el último; `tenants` no tiene control de concurrencia y no lo pide la historia.
- **Permiso de columna.** EF solo envía las columnas modificadas (`name`, `updated_at`, `updated_by`), así que el permiso de columna basta. Si un cambio futuro de `tenants` necesita otra columna, tendrá que concederla en su historia.

- **Nombre visible.** `list_my_tenants` y `preview_invitation` ya usan `coalesce(b.display_name, t.name)`, así que no cambian. La respuesta sigue dando `branding.displayName` siempre con valor. HU-08.01 decidirá cómo se pone un nombre visible distinto.

## Riesgos

- Si el `revoke` de la tabla no se repite en `app_api.sql`, el grant general devuelve el `UPDATE` completo: el criterio 6 lo prueba contra la base de las pruebas, que aplica ese archivo (`DatabaseFixture`).
