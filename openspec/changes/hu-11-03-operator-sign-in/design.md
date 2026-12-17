## Contrato

- Supabase Auth, correo y contraseña (`signInWithPassword` de `@supabase/supabase-js`). Solo URL y **clave publicable**; la `service_role` nunca llega a la web.
- `GET /api/v1/platform/tenants?pageSize=1` (HU-01.14) confirma que es operador: 200 sí; 403 `INSUFFICIENT_ROLE` no.

## Flujo de entrada

1. `signInWithPassword`. Credenciales inválidas → «El correo o la contraseña no coinciden.».
2. Llamada de confirmación. 200 → `/academias`. 403 `INSUFFICIENT_ROLE` → `signOut` y «Esta cuenta no tiene acceso al panel.».
3. Cualquier otro fallo (sin conexión, 500) → `signOut` y el mensaje del `ApiError` (HU-11.04).

Mientras tanto, «Entrar» queda bloqueado. No se distingue un correo que no existe de una contraseña errada.

## Archivos

- `shared/auth/supabase.ts`: cliente con `auth: { storage: window.sessionStorage, persistSession: true, autoRefreshToken: true }`.
- `shared/auth/session.ts` (de HU-11.04): se completa con `signIn`, `end` (`signOut({ scope: 'local' })`), `getAccessToken` (`getSession`) y el correo como signal.
- `shared/auth/session.guard.ts`: guarda funcional; sin sesión → `/entrar`.
- `features/sign-in/pages/sign-in.page.ts` y `sign-in.routes.ts`: formulario reactivo (correo y contraseña obligatorios).
- `app.routes.ts`: `/entrar` fuera del shell; `/academias` y el resto bajo el shell con la guarda; `''` y rutas desconocidas → `/academias`. La pantalla de academias queda como un título hasta HU-11.07.
- Menú: bloque inferior de W2 (iniciales «OP», «Operador», correo, «Salir»; cerrado, iniciales y botón).

## Configuración local

En `apps/web/.env` (ignorado): `SUPABASE_URL=http://127.0.0.1:54321` y `SUPABASE_PUBLISHABLE_KEY` con la `ANON_KEY` de `corepack pnpm exec supabase status -o env`. `scripts/env.mjs` (nuevo en esta historia) lee ese archivo y las variables de entorno y escribe `src/shared/config/env.generated.ts` (ignorado por git; `''` si falta un valor); se encadena antes de `start`, `build`, `test` y `lint`. `.env.example` las lista vacías. En las pruebas el cliente de Supabase se sustituye.

Operador de la semilla local: `paula.platform@test.com` / `Test1234!`. Cuenta que no es operador: `ana.owner@test.com`.

## Decisiones

- La guarda mira solo la sesión: quien no es operador nunca queda con sesión, y la API repite el control en cada llamada.
- Si la pestaña se recarga entre los pasos 1 y 2, la lista responderá 403: en ese caso se aplica el mismo cierre y mensaje.
