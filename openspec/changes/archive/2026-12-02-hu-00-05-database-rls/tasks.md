## 1. Tests primero

- [x] 1.1 `[Int]` Todas las tablas de `public` con `rowsecurity = true`
- [x] 1.2 `[E2E]` `GET /rest/v1/tenants` con la anon key no devuelve filas (lo corre el orquestador)
- [x] 1.3 `[Int]` Miembro de A con `IgnoreQueryFilters()` no ve B; persona en A y B no escribe en B desde la ruta de A; sin claims o sin `app.tenant_id` cero filas; `update`/`delete` sobre B no afectan filas
- [x] 1.4 `[Int]` STAFF no borra lo reservado a OWNER/ADMIN (grant de `delete` solo en el fixture); VIEWER no escribe; DISABLED no pasa
- [x] 1.5 `[Int]` Dos peticiones seguidas (usuarios y academias distintos) sobre un pool de una conexión no comparten usuario ni academia
- [x] 1.6 `[Int]` `resolve_tenant_access(p_tenant_id)` usa `auth.uid()`; funciones con `search_path = ''` y `execute` solo para `app_api`; regresión de B3

## 2. Código

- [x] 2.1 `database/functions/is_member.sql`, `has_role.sql`, nueva firma de `resolve_tenant_access.sql` y grants en `database/roles/app_api.sql`
- [x] 2.2 `database/policies/*.sql` (una por tabla del núcleo) y migración `AddRlsPolicies` con recursos embebidos
- [x] 2.3 `RlsSessionInterceptor` (conexión) y registro en `AddDatabase`; `TenantRouteFilter` sin `userId`

## 3. Cierre

- [x] 3.1 Regenerar `apps/api/openapi/v1.json` (se espera sin cambios)
- [x] 3.2 Impactos en docs: `docs/security.md` 4.1 (B3, B5 y D2), `docs/architecture.md` (árbol de `database/`), texto de `core-database` y comentario de InitialCore
- [x] 3.3 Marcar HU-00.05 como Hecha en la tabla de su épica
- [x] 3.4 `openspec validate --strict`
