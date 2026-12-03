## Context

RLS exige `app.tenant_id`, que esta ruta no tiene. Una función temporal en la base local dio el resultado esperado en los criterios 1 a 3 y con una academia sin marca; después se deshizo. Falta probarla conectada como `app_api`.

## Goals / Non-Goals

**Goals:** una lectura acotada al usuario de la sesión.

**Non-Goals:** cambiar políticas, crear marcas, servir el logo.

## Contrato

`GET /api/v1/me/tenants` (Bearer)
- 200: `[{ tenantId, name, slug, role, branding: { displayName, primaryColor, logoUrl } }]`, ordenada por `displayName`.
- `branding` nunca es `null`; `primaryColor` puede serlo; `logoUrl` siempre lo es por ahora.
- 401 `UNAUTHENTICATED`.

## Decisions

- **Función `list_my_tenants()`:** `security definer`, `stable`, `search_path = ''`, sin parámetros. El usuario sale de `auth.uid()`, así que nadie puede pedir la lista de otro. Alternativa descartada: ampliar las políticas (darían más acceso a tablas completas).
- **Marca:** `left join`; sin marca se usa el nombre de la academia.
- **Logo:** no se lee `logo_path`; `logoUrl` es `null` fijo.
- **Sin páginas:** excepción a 6.2, aprobada por el Product Owner.
- **Orden:** por `displayName` y después por id, para que no cambie entre consultas.
- **Permisos:** ejecución solo para `app_api`.

## Archivos

- `Modules/Tenancy/Features/ListMyTenants/{Endpoint,Response,Handler}.cs` (sin petición, no hay validador) y `TenancyModule.cs`.
- `database/functions/list_my_tenants.sql`, `database/roles/app_api.sql`.
- `RawSqlRules.cs`: agrega solo el handler, por ruta completa.

## Migration Plan

Una migración `AddListMyTenants`, sin cambios de tablas. `Down` quita la función. Después se ejecuta `roles/app_api.sql`.

## Risks / Trade-offs

- [La función se salta RLS] → sin parámetros, solo lectura, filtro por usuario y pruebas de aislamiento.
- [El owner de una academia suspendida ve la lista vacía] → aceptado; el mensaje se decide en el móvil.
