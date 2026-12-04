## Context

- **Comprobado:** `app_api` no tiene `DELETE` en ninguna tabla (prueba `App_api_keeps_only_its_legitimate_privileges`, en verde hoy). Registrar una autorización revisa el vínculo solo en ese momento.
- **Leído en el código:** el historial de un borrado guarda la fila completa, con las columnas de la clave. Un `Remove()` sobre una entidad sin borrado lógico emite un `DELETE` real.
- **Sin comprobar:** los dos casos "a la vez" y el borrado de un vínculo de punta a punta.

## Goals / Non-Goals

**Goals:** quitar un vínculo equivocado sin dejar al jugador sin principal ni dejar autorizaciones de alguien no vinculado.

**Non-Goals:** borrar personas o roles, revocar autorizaciones de forma automática.

## Contrato

- `DELETE /api/v1/tenants/{tenantId}/players/{playerId}/guardians/{guardianId}` (Bearer; OWNER, ADMIN) → 204, sin cuerpo.
- 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `GUARDIAN_IS_PRIMARY` · 409 `GUARDIAN_HAS_CONSENTS`.

## Decisions

- **Orden de reglas:** el vínculo existe (404) → no es principal (409) → no tiene autorizaciones vigentes sobre el jugador (409) → borrar.
- **Borrado real:** `Remove()` del vínculo; el interceptor escribe la fila DELETE. Alternativa descartada: cerrar con una fecha, porque obliga a filtrar en todas las consultas y choca con la clave al volver a vincular.
- **Permiso:** `grant delete on public.guardian_links to app_api` en `app_api.sql`, después de los `revoke` generales. Política `guardian_links_delete` con academia de la ruta y rol OWNER o ADMIN.
- **A la vez con un cambio de principal:** transacción `RepeatableRead`. Si HU-02.04 cambió la fila después de leerla, Postgres da `40001`; se descarta lo leído y se repite, hasta 5 veces. Al repetir, si ya es principal, responde 409.
- **A la vez con una autorización:** quitar y registrar autorización usan transacción `Serializable`. Postgres detecta que uno leyó lo que el otro cambió y da `40001` a uno; ese se repite y, al repetir, ve el estado nuevo (404/409 al quitar, o `GUARDIAN_NOT_LINKED` al autorizar). Alternativa descartada: bloquear la fila con `FOR SHARE`, porque exige permiso de modificación a STAFF, que sí registra autorizaciones.
- **Errores nuevos:** `GUARDIAN_IS_PRIMARY` y `GUARDIAN_HAS_CONSENTS`, en el catálogo de 6.2.

## Archivos

- `Modules/People/Features/UnlinkGuardian/*` (endpoint y handler) y `PeopleModule.cs`.
- `Modules/People/Features/RegisterConsent/RegisterConsentHandler.cs` (transacción y reintento).
- `database/roles/app_api.sql`, `database/policies/guardian_links.sql` y la migración `AddGuardianLinkDelete`.
- Pruebas: `People/UnlinkGuardianTests.cs` (Int) y `DatabasePrivilegesTests.cs` (Int).

## Migration Plan

La migración aplica `guardian_links.sql`. El permiso lo da `app_api.sql`, que corre después de las migraciones, igual que hoy. Para volver atrás, `Down` quita `guardian_links_delete`; sin política, el permiso no borra nada.

## Risks / Trade-offs

- [Un borrado real no se recupera] → la fila completa queda en `audit_logs`, y se puede volver a vincular.
- [`Serializable` puede rechazar más transacciones de las necesarias] → solo se usa en estas dos operaciones, y se reintenta.
- [Cambia el código de HU-02.02] → sus pruebas deben seguir pasando sin cambios.
