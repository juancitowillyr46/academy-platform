Historia: docs/backlog/epic-10-mobile-foundations/hu-10-05-mobile-tenant-context-and-branding.md

## Why

HU-10.05 Contexto de academia y marca: sin academia activa, las llamadas `/api/v1/tenants/{tenantId}/...` no salen. Decide qué academia ve cada usuario en el celular (aislamiento), por eso los artefactos van completos.

## What Changes

- `apps/mobile/src/shared/tenant`: academia activa en Zustand, recordada en SecureStore junto con el usuario de la sesión; se borra al cerrar sesión. Consulta `GET /api/v1/me/tenants` con TanStack Query.
- Rutas: nueva `select-tenant` (selector del wireframe 2 y «sin academia» del wireframe 26); `(app)` exige sesión y academia. Con una academia se entra directo.
- Al abrir la app se usa la academia guardada y se confirma con `/me/tenants`; si ya no está, se va al selector.
- `shared/theme`: el color de la academia (si es uno de los cuatro probados) reemplaza `primary` y `primary-soft` en claro y oscuro; si no, el azul.
- Cliente de la API: `getTenantId` devuelve la academia activa.
- Inicio provisional: nombre de la academia y «Cambiar de academia» (con más de una); se quita la línea de prueba de `/me/tenants`.
- Seed: Los Pumas en verde y Tigres en morado (colores probados).
- Fuera de alcance: pestaña Academia (HU-01.11), logo (`logoUrl` es `null`), corregir `MemberRole` en el OpenAPI (HU-00.12).

## Capabilities

### New Capabilities

- `mobile-tenant-context`: academia activa del móvil y su marca.

### Modified Capabilities

Ninguna.

## Impact

- Nuevo: `apps/mobile/src/shared/tenant/`, `apps/mobile/src/shared/theme/brand.tsx`, `apps/mobile/src/features/tenant/`, `apps/mobile/app/select-tenant.tsx`.
- Cambia: `apps/mobile/app/_layout.tsx`, `apps/mobile/src/shared/api/api.ts`, `apps/mobile/src/shared/auth/session.tsx`, `apps/mobile/src/features/home/screens/home-screen.tsx`, `apps/mobile/package.json` (`zustand`), `pnpm-lock.yaml`, `database/seed/seed_local.sql` (solo colores).
- API, migraciones y OpenAPI: sin cambios.
- Docs: 3.8 (navegación, academia activa, marca, tabla de lo que existe).
