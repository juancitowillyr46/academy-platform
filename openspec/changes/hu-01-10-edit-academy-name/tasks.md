# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Unit]` Validador de `RenameTenantRequest`: vacío, solo espacios, 101 caracteres; 100 válido
- [x] 1.2 `[Int]` En `Tenancy/`: el owner cambia el nombre y `me/tenants` lo trae (también con marca sin nombre visible); ADMIN, STAFF y VIEWER → 403; `update` directo con sesión de admin → 0 filas; otra academia → 404 en `GET` y `PATCH`; suspendida → 403 `TENANT_SUSPENDED`; `update` de cada otra columna → permiso denegado; historial con autor, `before` y `after`, y mismo nombre sin historial; `GET` para owner y admin, 403 para staff y viewer
- [x] 1.3 Confirmar que las pruebas nuevas fallan (no compilaban sin el slice)

## 2. Base de datos

- [x] 2.1 `tenants_update` en `database/policies/tenants.sql`, permisos en `database/roles/app_api.sql`, `display_name` opcional y la migración `AddTenantRename`; la semilla sin `display_name`

## 3. API

- [x] 3.1 Historial de `tenants` en el interceptor de auditoría; las pruebas de auditoría que ya existen siguen pasando
- [x] 3.2 Slices `GetTenant` y `RenameTenant`
- [x] 3.3 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; todas las pruebas de la API pasan

## 4. Móvil

- [x] 4.1 Pantalla «Datos de la academia» (19) y su fila en la pestaña Academia
- [x] 4.2 `pnpm` lint, typecheck y Jest del móvil pasan
- [ ] 4.3 Ajustes aprobados tras la prueba en el celular (2026-12-06): ayuda del nombre, datos de la plataforma sin título y con la nota informativa con ícono; lint, typecheck y Jest pasan

## 5. Revisión manual en el celular `[M]`

- [ ] 5.1 Criterio 8 con owner y admin, en claro y oscuro (al final del flujo). Detener Supabase, la API y Metro al terminar

## 6. Cierre

- [x] 6.1 Aplicar los impactos en `docs/`: 5.2 y 5.4 de `data-model.md` (también `tenant_branding.display_name`), 4.3 de `security.md`
- [x] 6.2 Autorrevisión de aislamiento (8 puntos); pedir la revisión del Product Owner en el PR (permisos). Sin hallazgos en los 8 puntos
- [ ] 6.3 Marcar la historia como Hecha en la tabla de EP-01
- [ ] 6.4 `openspec validate --strict`
