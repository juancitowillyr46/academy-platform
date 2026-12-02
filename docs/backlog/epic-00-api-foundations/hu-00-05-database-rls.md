# HU-00.05 Seguridad en la base: RLS (barreras B1 y B5)
MVP · M · Depende de: HU-00.04

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica

**Descripción:** que la base de datos proteja los datos aunque la aplicación falle, para tener defensa en profundidad.

**Criterios de aceptación**
1. `[Int]` Dadas las tablas de `public`, cuando consulto `pg_tables.rowsecurity`, entonces todas tienen RLS activo.
2. `[E2E]` Dada la *anon key* pública, cuando llamo `GET /rest/v1/tenants`, entonces no devuelve filas.
3. `[Int]` Dado un miembro de A, cuando una consulta usa `IgnoreQueryFilters()` para leer datos de B, entonces Postgres no devuelve filas. **Prueba más importante de la épica.**
4. `[Int]` Dado un STAFF, cuando intenta un `delete` reservado a OWNER o ADMIN, entonces no se borra ninguna fila.
5. `[Int]` Dados dos requests seguidos de usuarios distintos sobre el mismo pool, entonces no comparten usuario ni tenant.

**Contrato:** —
**Notas técnicas:** `is_member` y `has_role` con `security definer`, `stable`, `set search_path = ''` con referencias cualificadas (como `resolve_tenant_access` de HU-00.04), `(select auth.uid())` y `app.tenant_id`; políticas por operación con `with check`; todo en `database/` y aplicado con migraciones.

**Notas de HU-00.04 (revisor de aislamiento):**
- `resolve_tenant_access(p_tenant_id, p_user_id)` pasa a tomar el usuario de la sesión de la base (`auth.uid()`, con los *claims* del JWT que la API fija por conexión) en lugar del parámetro `p_user_id`; así, ni un error en la API permite consultar la membresía de otro usuario.
- Las políticas de escritura deben comprobar la academia de la ruta (`app.tenant_id`) además de la membresía: una persona que está en dos academias no puede escribir en la otra desde la ruta de la primera. El interceptor de HU-00.04 ya lo exige en la aplicación; RLS lo repite como segunda barrera.
- Las políticas de `UPDATE` y `DELETE` llevan `using (tenant_id = current_setting('app.tenant_id')::uuid ...)` además de `with check`: es la segunda barrera si una entidad se arma a mano o si se usa SQL directo (HU-00.04 ya usa `TenantId` como token de concurrencia en la aplicación).
**Impacto en arquitectura:** —
**Impacto en documentación:** —
Cambio: openspec/changes/hu-00-05-database-rls
