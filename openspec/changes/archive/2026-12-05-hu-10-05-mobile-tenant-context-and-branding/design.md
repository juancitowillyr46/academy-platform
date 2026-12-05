## Context

- **Verificado (lectura de código, 2026-12-05):** `list_my_tenants()` devuelve solo membresías `ACTIVE` de academias `ACTIVE`. Seed: `ana.owner` 1 academia, `gloria.two` 2, `felipe.noacademy` 0, `hugo.suspended` 0. La base acepta cualquier `#RRGGBB`; el seed usa `#0B5D1E` y `#E8590C`, fuera de los cuatro probados. NativeWind 5.0.0-rc.2 exporta `vars()`. `MemberRole` sale `{}` en el OpenAPI (el cliente lo tipa `unknown`).
- **Sin verificar:** que `vars()` cambie los colores del tema en el iPhone, también dentro de un `Modal`. Primera tarea.
- **Decisiones del Product Owner (evaluación):** «Cambiar de academia» en el inicio provisional hasta HU-01.11; tablero «26 · Sin academia»; solo los cuatro colores probados; seed con esos colores; roles «Dueño», «Administrador», «Personal», «Solo consulta»; entrar con la academia guardada y confirmar en segundo plano; `MemberRole` en HU-00.12.

## Goals / Non-Goals

**Goals:** elegir y recordar la academia por usuario, `getTenantId` real, marca por academia, «sin academia».

**Non-Goals:** pestañas y pestaña Academia, logo, invitaciones (HU-10.07), corregir el OpenAPI.

## Contrato

- Consume `GET /api/v1/me/tenants` → `[{ tenantId, name, slug, role, branding: { displayName, primaryColor, logoUrl } }]`; 401 cierra la sesión (HU-10.03).
- Rutas: `/select-tenant` (guard: sesión y sin academia activa); `/(app)/...` (guard: sesión y academia activa); `/(auth)/login` (sin sesión).
- `getTenantId()` = `tenantId` de la academia activa, o `null`.

## Decisions

- **`shared/tenant/active-tenant.ts`:** store de Zustand `{ tenant, hydrated, select(tenant, userId), clear() }` con `tenant = { tenantId, displayName, role, primaryColor }`. Persistencia manual en SecureStore, clave `active-tenant`, valor JSON `{ userId, tenant }` (menos de 300 bytes). `hydrate(userId)` lee la clave y solo la usa si `userId` coincide con el de la sesión; si no, la borra. Zustand por 6.5 (estado de la app fuera de React: `getTenantId` lo lee con `getState()`). Sin `persist` de Zustand: la validación por usuario es explícita.
- **`shared/tenant/use-my-tenants.ts`:** `useQuery(["me", "tenants"])` sobre `api.GET("/api/v1/me/tenants")`, solo con sesión. El rol se normaliza a uno de los cuatro conocidos; otro valor se muestra vacío.
- **Revalidación:** un efecto en el layout raíz, con la lista cargada: si la academia activa no está, `clear()` (va al selector); si está, actualiza nombre, rol y color.
- **Cerrar sesión:** el manejador de `SIGNED_OUT` de `SessionProvider` llama a `clear()` (borra el store y SecureStore). La sesión de otro usuario nunca hereda la academia (además de la comprobación de `userId`).
- **Rutas:** en `app/_layout.tsx`, `Stack.Protected` con `session && tenant` para `(app)`, `session && !tenant` para `select-tenant` y `!session` para `(auth)`. La pantalla de carga espera también a `hydrated`.
- **`features/tenant/screens/select-tenant-screen.tsx`:** con la lista: 0 → «sin academia» (wireframe 26: título, texto, correo de la sesión, «Salir» secundario con la misma confirmación de HU-10.03); 1 → `select` automático; 2 o más → lista del wireframe 2 (cuadro de 44 con iniciales en el color de la academia, nombre, rol, chevron). Cargando: indicador. Error: aviso del patrón 5 («No pudimos cargar tus academias», código de soporte, «Reintentar»).
- **`shared/theme/brand.tsx`:** tabla de los cuatro colores probados con `primary` y `primary-soft` precalculados en claro y oscuro (6.5: soft = 13 % sobre `background` claro, 22 % sobre el oscuro). `BrandProvider` envuelve la navegación en un `View` con `style={vars({ "--primary": …, "--primary-soft": … })}` según `useColorScheme()`. Color desconocido o `null` → sin `vars` (azul de `global.css`). `on-primary` no cambia (6.5 lo fija igual para los cuatro).
- **Inicio:** título con `displayName`; «Cambiar de academia» (secundario) solo si la lista tiene más de una: `clear()` y el guard lleva al selector. Se borra `ApiCheck`.
- **`api.ts`:** `getTenantId: () => useActiveTenant.getState().tenant?.tenantId ?? null`.
- **Seed:** `tenant_branding.primary_color` de Los Pumas `#1E6B45` y de Tigres `#6D28D9`. Solo datos ficticios; sin migración.

## Archivos

- `apps/mobile/src/shared/tenant/` (`active-tenant.ts`, `use-my-tenants.ts`), `apps/mobile/src/shared/theme/brand.tsx`.
- `apps/mobile/src/features/tenant/screens/select-tenant-screen.tsx`, `apps/mobile/app/select-tenant.tsx`.
- `apps/mobile/app/_layout.tsx`, `apps/mobile/src/shared/api/api.ts`, `apps/mobile/src/shared/auth/session.tsx`, `apps/mobile/src/features/home/screens/home-screen.tsx`.
- `apps/mobile/__tests__/tenant-routing.test.tsx`; se ajusta `__tests__/auth-routing.test.tsx` (con sesión ahora hace falta academia para ver el inicio).
- `apps/mobile/package.json`, `pnpm-lock.yaml`, `database/seed/seed_local.sql`.

## Migration Plan

Sin migraciones. El seed cambia dos colores; se aplica con `corepack pnpm db:reset`.

## Risks / Trade-offs

- [`vars()` no cambia el tema en el celular] → se prueba primero; plan B: también `--color-primary`/`--color-primary-soft`, o `VariableContextProvider`.
- [Academia de otro usuario en el celular] → `clear()` en `SIGNED_OUT` y `userId` guardado junto a la academia.
- [Academia guardada sin acceso] → revalidación con `/me/tenants`; mientras llega, una llamada a esa academia responde 404/403 y se muestra su mensaje.
- [Rol desconocido por `MemberRole` sin valores] → se muestra vacío hasta HU-00.12.
