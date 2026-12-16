## Contrato

**`GET /api/v1/platform/tenants?search&status&page&pageSize`** (`PlatformPolicies.PlatformAdmin`)

- `search`: opcional, ≤ 100 caracteres, sin caracteres de control. `status`: `ACTIVE` o `SUSPENDED`. `page` ≥ 1; `pageSize` 20 por defecto, máximo 100 (fuera de rango se ajusta, como en las demás listas).
- 200 `PagedResult<PlatformTenantItem>`: `{ items: [{ id, name, slug, status, createdAt, ownerEmail, ownerInvitation }], page, pageSize, totalCount, totalPages }`. `ownerEmail` y `ownerInvitation` pueden ser `null`.
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE`.

Ejemplo de elemento:

```json
{ "id": "20000000-0000-0000-0000-000000000001", "name": "Academia Los Pumas", "slug": "los-pumas",
  "status": "ACTIVE", "createdAt": "2026-10-03T14:00:00Z", "ownerEmail": "ana.owner@test.com", "ownerInvitation": null }
```

## Archivos

- `Modules/Tenancy/.../Features/ListPlatformTenants/`: endpoint, handler y respuesta (`OwnerInvitationStatus { Pending, Expired }` como enumerado, para que el contrato declare sus valores).
- `database/functions/list_platform_tenants.sql`; grant en `roles/app_api.sql`; migración `AddPlatformTenantList`.

## Decisiones

- La función es `stable`, `security definer`, con `search_path` vacío; `revoke` a `public`, `anon`, `authenticated` y `service_role`. Comprueba `platform_admins` con `auth.uid()`: si no, no devuelve filas. La API ya exige la política antes.
- El total viene en la misma consulta, aunque la página pedida no tenga filas.
- Búsqueda con `strpos(lower(name), lower(texto))`: `%` y `_` no son comodines. Los acentos sí distinguen (la historia solo pide mayúsculas).
- Orden `created_at desc, id desc`.
- Dueño: la invitación `OWNER` sin aceptar ni cancelar (`PENDING` si no venció, si no `EXPIRED`); si no hay, el correo del miembro `OWNER` activo más antiguo, con `ownerInvitation` `null`.

## Riesgos

- Devuelve el correo de todos los dueños: lo protege la comprobación dentro de la función, probada con la sesión de un owner.
