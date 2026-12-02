# HU-00.10 Auditoría y borrado lógico
MVP · M · Depende de: HU-00.05, HU-00.06

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/audit-soft-delete

**Descripción:** registrar automáticamente quién crea, modifica y borra cada registro, y aplicar el borrado lógico de forma uniforme, para tener trazabilidad sin código repetido en cada funcionalidad.

**Criterios de aceptación**
1. `[Int]` Dado un usuario que crea y luego modifica un registro, entonces `created_by`, `updated_by`, `created_at` y `updated_at` quedan con su usuario y la hora, sin que el código de la funcionalidad los asigne.
2. `[Int]` Dado un alta, un cambio o un borrado en una tabla del tenant, entonces `audit_logs` registra la acción, la tabla, el id y los campos antes y después; cuando actúa el worker, `actor_type = SYSTEM`.
3. `[Int]` Dado un `Remove()` sobre una entidad con borrado lógico, entonces se guardan `deleted_at` y `deleted_by`, la fila sigue en la base y deja de aparecer en listas y búsquedas por id (404).
4. `[Int]` Dada una consulta que apaga solo el filtro `SoftDelete`, entonces ve los borrados de su academia y nunca los de otra (el filtro `Tenant` sigue activo).
5. `[Int]` Dado un `DELETE` físico ejecutado con `app_api` sobre una tabla con borrado lógico, financiera o legal, entonces Postgres lo rechaza.
6. `[Int]` Dadas las entidades del núcleo con `tenant_id` (`TenantMember`, `TenantInvitation`, `TenantLegalProfile`, `TenantBranding`), entonces son entidades de academia: con el contexto de A no se ve B, sus altas y cambios generan `audit_logs` (también donde `TenantId` es la clave), y `TokenHash` e `InvoicingCredentialsRef` nunca aparecen con su valor.
7. `[Int]` Dado un cambio que solo toca columnas sensibles (`[AuditIgnore]`), entonces `audit_logs` guarda igualmente la fila con el nombre de la columna y el valor `[REDACTED]`, nunca el valor real.
8. `[Arq]` Dado el código de `src/`, entonces toda entidad con propiedad `TenantId` es `ITenantEntity`, y no hay operaciones masivas (`ExecuteUpdate`/`ExecuteDelete`), SQL directo ni acceso ADO.NET (`NpgsqlCommand`, `CreateCommand`, `ExecuteNonQuery`…) fuera de los archivos justificados.
9. `[Int]` Dado un usuario que no es miembro de una academia, entonces no lee su `audit_logs`, ni por la API ni en sesión SQL como `app_api`.
10. `[Int]` Dado `audit_logs`, entonces es inmutable en dos capas: `app_api` no puede hacer `UPDATE` ni `DELETE` (Postgres lo rechaza con los permisos finales) y EF lanza `InvalidOperationException` si una fila `AuditLog` queda `Modified` o `Deleted`, también en `SaveChanges` síncrono.
11. `[Int]` Dado un `Remove()` armado a mano con el id de B y el `TenantId` de A (desde la ruta de A), entonces la fila de B queda intacta, sin `deleted_at`, y no se escribe ninguna fila nueva en `audit_logs`.
12. `[Int]` Dado un cambio del `TenantId` de `TenantBranding` o `TenantLegalProfile` (donde es la clave), entonces EF o el interceptor lo rechazan y también la base como `app_api`; la fila no cambia.
13. `[Int]` Dados los permisos reales de la imagen de Supabase, entonces `anon` y `authenticated` no tienen ningún privilegio (`SELECT`, `INSERT`, `UPDATE`, `DELETE`, `TRUNCATE`…) sobre ninguna tabla ni secuencia de `public`, tampoco las creadas después por el migrador, y `app_api` (con o sin `set role authenticated`) no puede vaciar ni borrar tablas; `app_api` conserva solo `select`, `insert` y `update`.
14. `[Int]` Dado el estado final tras `db:reset` (recrear `public`, migraciones y `database/roles/app_api.sql`), entonces ningún grant de Supabase vuelve a `anon`/`authenticated` y el permiso de `audit_logs` nunca queda a medias (el script de roles corre en una sola transacción).

**Contrato:** regla para todos los endpoints `DELETE` de catálogos: 204 y borrado lógico; el recurso borrado responde 404; en uso → 409 `*_IN_USE`.
**Notas técnicas:** interfaces `IAuditable` y `ISoftDeletable`; filtros con nombre de EF Core 10 (`Tenant`, `SoftDelete`); `revoke delete` en la migración; índices únicos parciales `where deleted_at is null`.
**Impacto en arquitectura:** ADR 0023; cambia el interceptor de HU-00.04 (ahora también audita) y las migraciones de todas las tablas.
**Impacto en documentación:** [5.2](../../data-model.md#52-convenciones-de-tablas), [5.4](../../data-model.md#54-diccionario-de-datos) (columnas comunes), 5.5.

**Pruebas de HU-00.01 a HU-00.07 y HU-00.10:** 3 `[Unit]` · 1 `[Arq]` · 21 `[Int]` · 2 `[E2E]` = 27.
