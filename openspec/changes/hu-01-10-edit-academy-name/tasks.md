# Tasks

## 1. Pruebas primero

- [ ] 1.1 `[Unit]` Validador de `RenameTenantRequest`: vacío, solo espacios, 101 caracteres; 100 válido
- [ ] 1.2 `[Int]` En `Tenancy/`: el owner cambia el nombre y `me/tenants` lo trae; ADMIN, STAFF y VIEWER → 403; `update` directo con sesión de admin → 0 filas; otra academia → 404 en `GET` y `PATCH`; suspendida → 403 `TENANT_SUSPENDED`; `update` de cada otra columna → permiso denegado; historial con autor, `before` y `after`, y mismo nombre sin historial; `GET` para owner y admin, 403 para staff y viewer
- [ ] 1.3 Confirmar que las pruebas nuevas fallan

## 2. Base de datos

- [ ] 2.1 `tenants_update` en `database/policies/tenants.sql`, permisos en `database/roles/app_api.sql` y la migración `AddTenantRename`

## 3. API

- [ ] 3.1 Historial de `tenants` en el interceptor de auditoría; las pruebas de auditoría que ya existen siguen pasando
- [ ] 3.2 Slices `GetTenant` y `RenameTenant`
- [ ] 3.3 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; todas las pruebas de la API pasan

## 4. Móvil

- [ ] 4.1 Pantalla «Datos de la academia» (19) y su fila en la pestaña Academia
- [ ] 4.2 `pnpm` lint, typecheck y Jest del móvil pasan

## 5. Revisión manual en el celular `[M]`

- [ ] 5.1 Criterio 8 con owner y admin, en claro y oscuro (al final del flujo). Detener Supabase, la API y Metro al terminar

## 6. Cierre

- [ ] 6.1 Aplicar los impactos en `docs/`: 5.2 y 5.4 de `data-model.md`, 4.3 de `security.md`
- [ ] 6.2 Autorrevisión de aislamiento (8 puntos); pedir la revisión del Product Owner en el PR (permisos)
- [ ] 6.3 Marcar la historia como Hecha en la tabla de EP-01
- [ ] 6.4 `openspec validate --strict`
