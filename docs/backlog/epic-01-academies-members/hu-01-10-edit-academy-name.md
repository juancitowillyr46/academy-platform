# HU-01.10 Cambiar el nombre de la academia
MVP · S · Depende de: HU-01.01, HU-01.11

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica
Cambio: openspec/changes/hu-01-10-edit-academy-name

**Descripción:** como owner, quiero corregir el nombre de mi academia desde el celular, para que mi equipo y los acudientes la vean bien escrita sin pedírselo a la plataforma.

**Criterios de aceptación**
1. `[Int]` Dado un owner, cuando cambia el nombre, entonces queda guardado → 200 con `id` y `name`, y la lista de sus academias (HU-01.02) muestra el nombre nuevo, también si la academia tiene marca sin nombre visible propio.
2. `[Unit]` Dado un nombre vacío, solo con espacios o de más de 100 caracteres, entonces responde 400 `VALIDATION_ERROR` con el campo. Los espacios al inicio y al final se quitan.
3. `[Int]` Dado un ADMIN, STAFF o VIEWER, cuando cambia el nombre, entonces responde 403 `INSUFFICIENT_ROLE` y la base también lo impide.
4. `[Int]` Dado un owner de otra academia, cuando cambia el nombre, entonces responde 404 y nada cambia.
5. `[Int]` Dada una academia suspendida, entonces responde 403 `TENANT_SUSPENDED` y nada cambia.
6. `[Int]` La base impide que la API cambie cualquier otra columna de `tenants` (`slug`, `status`, `suspended_reason`, `business_type`, `timezone`, `currency`, `settings`), aunque el código lo intente.
7. `[Int]` Dado un cambio, entonces queda en `audit_logs` con su autor, el nombre anterior y el nuevo. Guardar el mismo nombre responde 200 y no agrega historial.
8. `[M]` En el móvil, la pantalla "Datos de la academia" (boceto 19, fila del bloque "Tu academia" en la pestaña Academia) deja al owner cambiar el nombre con "Guardar cambios" (con la ayuda "Así aparece tu academia para tu equipo y los acudientes." y el aviso "Nombre guardado") y muestra, sin título, la zona horaria, la moneda y la dirección web con la nota "Estos datos los configura la plataforma." y el ícono de información; un admin la ve sin poder cambiar nada.
9. `[Int]` Dado un owner o admin, cuando consulta la academia, entonces recibe `id`, `name`, `slug`, `timezone` y `currency` → 200; un STAFF o VIEWER recibe 403 `INSUFFICIENT_ROLE`, y un miembro de otra academia, 404.

**Contrato**
- `GET /api/v1/tenants/{tenantId}` (OWNER, ADMIN) → 200 `{ id, name, slug, timezone, currency }`
- `PATCH /api/v1/tenants/{tenantId}` (OWNER) → 200
- Petición: `{ name }`
- Respuesta: `{ id, name }`
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND`

**Notas técnicas:** hoy `tenants` solo tiene política de lectura y la API tiene `UPDATE` sobre todas las tablas. Se agrega la política `tenants_update` (solo OWNER de la academia de la ruta) y se le quita a `app_api` el `UPDATE` de la tabla, devolviéndolo solo en `name`, `updated_at` y `updated_by` (en `database/roles/app_api.sql`, como ya se hace con `audit_logs`). `tenants` no es una tabla del tenant (`ITenantEntity`), así que hoy sus cambios no llegan a `audit_logs`: se registra en el mismo `audit_logs` con `tenant_id` = `id` de la academia, igual que los demás cambios (decisión del Product Owner, 2026-12-06). La consulta (criterio 9) existe porque la pantalla 19 lee el nombre y muestra los datos que cambia soporte; ninguna ruta los entregaba (decisión del Product Owner, 2026-12-06). Cambiar la zona horaria, la moneda, la dirección web y las etiquetas queda fuera: las cambia soporte (ADR 0031). Logo, colores y nombre visible siguen en HU-08.01. El nombre visible de la marca (`tenant_branding.display_name`) pasa a ser opcional: sin él, la app muestra el nombre de la academia; la semilla local deja de ponerlo, para que el cambio se vea al probar (decisión del Product Owner, 2026-12-06).

**Impacto en arquitectura:** —
**Impacto en documentación:** [5.2 y 5.4](../../data-model.md) (`tenants` con historial en `audit_logs` y su política de cambio; `tenant_branding.display_name` opcional), [4.3](../../security.md#43-usuarios-tenants-y-membresías) (permisos de columna de `app_api` en `tenants`).
