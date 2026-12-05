Historia: docs/backlog/epic-10-mobile-foundations/hu-10-03-mobile-authentication.md

## Why

HU-10.03 Autenticación con Supabase en el móvil: sin sesión la app no puede llamar a la API. Es la primera historia del móvil que maneja credenciales y tokens (seguridad), por eso los artefactos van completos.

## What Changes

- `apps/mobile/src/shared/auth`: cliente de Supabase con la sesión guardada en trozos en SecureStore (en la web, `localStorage`), renovación automática mientras la app está activa, y un proveedor de sesión con `signIn` y `signOut`.
- Rutas: `app/(auth)/login` sin sesión y `app/(app)/` con sesión (el inicio actual se mueve ahí); el layout raíz protege cada grupo y mantiene la pantalla de carga hasta leer la sesión.
- La instancia del cliente de la API (HU-10.02) se crea con `EXPO_PUBLIC_API_URL`, el token de la sesión y un `onUnauthorized` que cierra la sesión y lleva al login.
- Cerrar sesión borra la caché de TanStack Query.
- Login según el wireframe «1 · Entrar» (sin «Crear cuenta») con mensajes en español para los errores de Supabase Auth; tras un 401, «Tu sesión terminó. Entra de nuevo». Botón «Salir» con confirmación (wireframe «25 · ¿Salir?») en el inicio provisional, hasta que la pestaña Academia (HU-01.11) lo reciba.
- Solo en desarrollo, el inicio llama a `GET /api/v1/me/tenants` para la prueba manual desde el celular.
- Fuera de alcance: registro e `invite/[token]` (HU-10.07), academia activa y selector (HU-10.05), recuperar contraseña.

## Capabilities

### New Capabilities

- `mobile-authentication`: sesión de Supabase en el móvil y rutas protegidas.

### Modified Capabilities

Ninguna.

## Impact

- Nuevo: `apps/mobile/src/shared/auth/`, `apps/mobile/src/features/auth/`, `apps/mobile/app/(auth)/`, `apps/mobile/app/(app)/`, `apps/mobile/.env.example`, `apps/mobile/src/shared/api/api.ts`.
- Cambia: `apps/mobile/app/_layout.tsx`, `apps/mobile/src/features/home/screens/home-screen.tsx`, `apps/mobile/package.json` (`@supabase/supabase-js`, `expo-secure-store`), `pnpm-lock.yaml`. Se borra `apps/mobile/app/index.tsx`.
- API, base de datos y OpenAPI: sin cambios.
- Docs: 3.8 (stack, navegación, desarrollo con el celular contra la API local, tabla de lo que existe).
