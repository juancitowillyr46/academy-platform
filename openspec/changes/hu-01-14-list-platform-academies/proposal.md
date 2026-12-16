Historia: [docs/backlog/epic-01-academies-members/hu-01-14-list-platform-academies.md](../../../docs/backlog/epic-01-academies-members/hu-01-14-list-platform-academies.md)

# Proposal: HU-01.14 Listar las academias (operador)

Quién: **Claude** (API). Rama: `hu-01-14-list-platform-academies`. Depende de HU-01.01 y HU-01.09 (hechas). La usan HU-11.03 y HU-11.07 (web).

## Why

El operador necesita ver qué academias existen, su estado y a cuáles les falta que el dueño entre. No es miembro de ninguna, así que RLS se las oculta.

## What Changes

- `GET /api/v1/platform/tenants` con búsqueda, filtro por estado y páginas, solo para administradores de plataforma.
- Función `security definer` `list_platform_tenants`, que devuelve únicamente las columnas de la lista.

## Capabilities

### New Capabilities
- `platform-academies`: lo que el operador ve y hace sobre las academias, sin entrar en ellas.

## Impact

- Módulo `Tenancy`: slice `ListPlatformTenants`.
- `database/functions/list_platform_tenants.sql`, `roles/app_api.sql` y una migración. Sin tablas nuevas.
- `v1.json` y `packages/api-client`.
- Documentación: [4.3](../../../docs/security.md#43-usuarios-tenants-y-membresías) (lo que el operador puede ver).
- **Delicada (aislamiento y datos personales: correo del dueño):** el Product Owner revisa el PR.
