# HU-01.15 Suspender y reactivar una academia
MVP · M · Depende de: HU-01.14

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-01-15-suspend-reactivate-academy

**Descripción:** como administrador de plataforma, quiero suspender una academia y reactivarla después, para cortar su acceso sin borrar sus datos.

**Criterios de aceptación**
1. `[Int]` Dado un administrador de plataforma, cuando suspende una academia activa con un motivo, entonces queda `SUSPENDED` con ese motivo → 200; desde la siguiente petición sus miembros reciben 403 `TENANT_SUSPENDED`, sus invitaciones no se pueden usar y las demás academias no cambian.
2. `[Int]` Dado un administrador, cuando reactiva una academia suspendida, entonces queda `ACTIVE`, sin motivo, y sus miembros vuelven a entrar con los mismos datos → 200.
3. `[Unit]` Dado un motivo vacío, solo con espacios o de más de 500 caracteres, entonces responde 400 `VALIDATION_ERROR` con el campo. Los espacios al inicio y al final se quitan.
4. `[Int]` Dada una academia inexistente, entonces responde 404 `RESOURCE_NOT_FOUND`; suspender una ya suspendida, 409 `TENANT_ALREADY_SUSPENDED`; reactivar una activa, 409 `TENANT_NOT_SUSPENDED`. No cambia nada.
5. `[Int]` Dado un usuario que no es administrador de plataforma, aunque sea owner de la academia, entonces responde 403 `INSUFFICIENT_ROLE` (sin sesión, 401) y no cambia nada; tampoco puede hacerlo directamente en la base.
6. `[Int]` Dado un cambio de estado, entonces `audit_logs` guarda en la misma transacción el estado y el motivo anteriores y nuevos, con el administrador como autor; y el administrador no obtiene acceso a los datos de la academia.

**Contrato**
- `POST /api/v1/platform/tenants/{id}/suspend` · petición `{ reason }` → 200 `{ id, status }`
- `POST /api/v1/platform/tenants/{id}/reactivate` · sin cuerpo → 200 `{ id, status }`
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND` · 409 `TENANT_ALREADY_SUSPENDED` · 409 `TENANT_NOT_SUSPENDED`

**Notas técnicas:** `tenants.status` y `tenants.suspended_reason` ya existen. `app_api` no puede cambiarlos (HU-01.10): lo hace una función `security definer` que comprueba `platform_admins` y escribe `audit_logs`, porque el administrador no es miembro. El motivo no lo devuelve ninguna ruta de academia. La suspensión por falta de pago (HU-09.04) deberá distinguirse de esta para no reactivar sola una academia suspendida a mano.
**Impacto en arquitectura:** funciones `suspend_tenant` y `reactivate_tenant`; nueva excepción a la auditoría por interceptor.
**Impacto en documentación:** [4.3](../../security.md#43-usuarios-tenants-y-membresías), [5.2 y 5.4](../../data-model.md) (excepción de auditoría), catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `TENANT_ALREADY_SUSPENDED`, `TENANT_NOT_SUSPENDED`; `CLAUDE.md` (excepción de auditoría).
