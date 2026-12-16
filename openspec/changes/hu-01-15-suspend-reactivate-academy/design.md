## Contrato

**`POST /api/v1/platform/tenants/{id}/suspend`** · `{ "reason": "Falta de pago de dos meses." }` → 200 `{ "id": "…", "status": "SUSPENDED" }`

**`POST /api/v1/platform/tenants/{id}/reactivate`** · sin cuerpo → 200 `{ "id": "…", "status": "ACTIVE" }`

Errores: 400 `VALIDATION_ERROR` (`reason`) · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND` · 409 `TENANT_ALREADY_SUSPENDED` · 409 `TENANT_NOT_SUSPENDED`.

Mensajes en `packages/domain`: «La academia ya estaba suspendida.» y «La academia ya estaba activa.».

## Archivos

- `Modules/Tenancy/.../Features/SuspendTenant/` (endpoint, petición, validador, handler, respuesta) y `ReactivateTenant/`.
- `database/functions/suspend_tenant.sql` y `reactivate_tenant.sql`; grants en `roles/app_api.sql`; migración `AddTenantSuspension`.

## Decisiones

- Las funciones son `security definer`, con `search_path` vacío y `revoke` a `public`, `anon`, `authenticated` y `service_role`. El autor es `auth.uid()`, nunca un parámetro, y debe estar en `platform_admins`. `app_api` sigue sin poder cambiar `status` ni `suspended_reason` (HU-01.10).
- `select … for update` sobre la academia: dos suspensiones a la vez dan un 200 y un 409, y una sola fila de historial.
- Auditoría igual que la de `renew_owner_invitation`: `entity = 'tenants'`, `tenant_id` = la academia, solo `status` y `suspended_reason`. Es la cuarta excepción al interceptor: se anota en `CLAUDE.md` y en `data-model.md`.
- El 403 a los miembros ya lo da `TenantRouteFilter`, y las rutas de invitación ya responden `TENANT_SUSPENDED`: no se tocan, se prueban.
- No se revocan sesiones ni invitaciones. Una invitación sigue venciendo mientras dure la suspensión.

## Riesgos

- El corte está en la API (barrera B3), no en las políticas RLS: es el diseño actual. Las apps no leen tablas directamente (`anon` y `authenticated` no tienen permisos).
- La suspensión por falta de pago automática (HU-09.04) deberá distinguirse de esta para no reactivar sola una suspensión manual. No se resuelve aquí.
