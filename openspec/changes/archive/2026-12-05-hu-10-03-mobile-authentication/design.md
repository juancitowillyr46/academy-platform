## Context

- **Verificado (Supabase local, 2026-12-05):** el JSON de la sesión mide 1764 bytes y el token dura 3600 s; SecureStore admite unos 2048 bytes por valor. Supabase Auth responde por la IP de la red (`192.168.0.192:54321`) y el token sigue emitido por `http://127.0.0.1:54321/auth/v1`, el `Issuer` que la API espera. Errores: `invalid_credentials` (400), `email_not_confirmed`, `over_request_rate_limit`. La API escucha solo en `localhost:5080`.
- **Sin verificar:** que `@supabase/supabase-js` 2.120 funcione en Expo Go con React Native 0.88 sin polyfills, y que el firewall de Windows deje entrar al iPhone a los puertos 54321 y 5080. Primera tarea.
- **Decisiones del Product Owner (evaluación):** sesión en trozos en SecureStore; sin registro (pasa a HU-10.07); la llamada real a la API se prueba aquí; `localStorage` en la web; contrato = rutas + opciones del cliente.

## Goals / Non-Goals

**Goals:** login, cierre de sesión, sesión persistente y renovada, rutas protegidas, 401 → login, cliente de la API conectado.

**Non-Goals:** registro, invitaciones, academia activa, recuperar contraseña, la pestaña Academia (HU-01.11).

## Contrato

- Rutas: `/(auth)/login` (solo sin sesión), `/(app)/` (solo con sesión). Al iniciar sesión se va a `(app)`; al cerrarla, a `(auth)/login`.
- `createApiClient` (HU-10.02) se instancia una vez en `shared/api/api.ts`: `baseUrl = EXPO_PUBLIC_API_URL`; `getToken` = `access_token` de `supabase.auth.getSession()` (que renueva un token vencido antes de devolverlo); `getTenantId = () => null` hasta HU-10.05; `onUnauthorized` = `signOut`.
- Variables públicas en `apps/mobile/.env.local` (ignorado por git), documentadas en `.env.example`: `EXPO_PUBLIC_SUPABASE_URL`, `EXPO_PUBLIC_SUPABASE_ANON_KEY`, `EXPO_PUBLIC_API_URL`. Solo la anon key (pública); la `service_role` nunca.

## Decisions

- **`shared/auth/supabase.ts`:** `createClient` con `auth: { storage, autoRefreshToken: true, persistSession: true, detectSessionInUrl: false }`. Un listener de `AppState` llama a `startAutoRefresh` al volver a primer plano y a `stopAutoRefresh` al salir (guía de Supabase para React Native).
- **`shared/auth/chunked-secure-store.ts`:** adaptador `getItem/setItem/removeItem` que parte el valor en trozos de 1800 caracteres (`<key>.0`, `<key>.1`, …) y guarda el número de trozos en `<key>`; al escribir o borrar, elimina los trozos sobrantes. Claves solo con `[A-Za-z0-9._-]` (exigencia de SecureStore). En la web usa `localStorage`. Alternativa descartada: cifrar en AsyncStorage con una clave en SecureStore (dos paquetes más). Razón de 6.1: adaptador de un puerto externo (el `storage` que pide supabase-js).
- **`shared/auth/session.tsx`:** `SessionProvider` con `{ session, isLoading, signIn(email, password), signOut() }`, alimentado por `onAuthStateChange`. `signOut` es idempotente (varios 401 a la vez llaman una sola vez a Supabase) y borra la caché de TanStack Query (`queryClient.clear()`), para que otro usuario no vea datos ajenos. Si Supabase no responde al cerrar, la sesión local se borra igual (`scope: "local"`).
- **Rutas:** el layout raíz usa `Stack.Protected` de Expo Router: `guard={!!session}` para `(app)` y `guard={!session}` para `(auth)`. Mientras `isLoading`, sigue la pantalla de carga (junto con la fuente). `app/index.tsx` se borra; `app/(app)/index.tsx` monta el inicio.
- **`features/auth`:** `login-screen.tsx` según el wireframe «1 · Entrar» (logo, «Entra a tu academia», «Usa el correo con el que te invitaron», correo, contraseña, «Entrar»), sin «Crear cuenta» (HU-10.07), con `react-hook-form` y el `Button` del sistema de diseño. Si la sesión terminó por un 401, muestra arriba «Tu sesión terminó. Entra de nuevo» (wireframe «24 · Mensajes», 6): `signOut({ reason: "expired" })` lo deja en el proveedor de sesión. Los códigos de Supabase Auth se traducen en la feature (`auth-messages.ts`); un código desconocido muestra un mensaje genérico. No van en `packages/domain`, que traduce los `code` de la API.
- **Salir:** botón «Salir» en el inicio provisional (su lugar final es Academia › Tu cuenta, HU-01.11). Abre la confirmación del wireframe «25 · ¿Salir?»: «¿Salir de PlayerTech?», «Para volver a entrar tendrás que escribir tu correo y tu contraseña.», botones «Salir» (principal, no rojo: no borra nada) y «Cancelar». Componente `shared/ui/confirm-dialog` (patrón 4 de «24 · Mensajes»), que reutilizarán borrar y quitar.
- **Inicio:** Solo con `__DEV__`, una línea con el resultado de `GET /api/v1/me/tenants` (estado y número de academias) para la prueba manual; HU-10.05 la reemplaza por el selector.
- **Desarrollo con el celular:** la API se arranca con `dotnet run --urls http://0.0.0.0:5080` y una regla local de firewall de Windows para los puertos 5080 y 54321 (la crea el Product Owner, requiere administrador); `.env.local` usa la IP de la red del PC. No se cambia `launchSettings.json`.

## Archivos

- `apps/mobile/src/shared/auth/` (`supabase.ts`, `chunked-secure-store.ts`, `session.tsx`), `apps/mobile/src/shared/api/api.ts`.
- `apps/mobile/src/shared/ui/confirm-dialog/index.tsx`.
- `apps/mobile/src/features/auth/` (`screens/login-screen.tsx`, `auth-messages.ts`), `apps/mobile/src/features/home/screens/home-screen.tsx`.
- `apps/mobile/app/_layout.tsx`, `app/(auth)/login.tsx`, `app/(app)/_layout.tsx`, `app/(app)/index.tsx`; se borra `app/index.tsx`.
- `apps/mobile/.env.example`, `apps/mobile/package.json`, `pnpm-lock.yaml`.
- `apps/mobile/__tests__/auth-routing.test.tsx`; se ajusta `__tests__/root-layout.test.tsx` a la nueva ruta del inicio.

## Migration Plan

Sin migraciones. Sin cambios en la API.

## Risks / Trade-offs

- [supabase-js no funciona en Expo Go] → se prueba primero; plan B: agregar `react-native-url-polyfill` (avisar al Product Owner).
- [La sesión supera 2048 bytes] → resuelto con los trozos.
- [Token vencido produce un 401 falso] → `getToken` usa `getSession()`, que lo renueva antes.
- [Varios 401 a la vez] → `signOut` idempotente.
- [Datos de otro usuario en la caché] → `queryClient.clear()` al cerrar sesión.
- [La API expuesta en la red local durante la prueba] → solo mientras se prueba; se detiene al terminar y la regla de firewall queda en manos del Product Owner.
