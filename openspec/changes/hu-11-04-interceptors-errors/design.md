## Contrato

Sin rutas. Errores de la API: `application/problem+json` con `code`, `traceId` y `errors` (`ApiProblem` en `packages/api-client`).

## Archivos (`apps/web/src/shared/`)

- `auth/session.ts`: servicio `Session` con `getAccessToken(): Promise<string | null>` y `end(): Promise<void>`. Aquí solo existe la forma, sin Supabase (no hay token y `end` no hace nada más); HU-11.03 la completa.
- `http/auth.interceptor.ts`: agrega `Authorization: Bearer` solo si la URL empieza por `/api/`. Una URL absoluta no lo lleva nunca, así el token no sale del origen.
- `http/error.interceptor.ts`: solo para `/api/`. Convierte `HttpErrorResponse` en `ApiError`. Ante 401: `session.end()` y `router.navigateByUrl('/entrar')`.
- `http/api-error.ts`: `ApiError { code: string | null; fieldErrors: Record<string, string>; traceId: string | null; message: string }`.
- `app.config.ts`: `provideHttpClient(withFetch(), withInterceptors([authInterceptor, errorInterceptor]))`.

## Decisiones

- El mensaje sale de `toUserMessage(problem)`, que ya añade el `traceId` en códigos desconocidos; los campos, de `fieldErrors(problem)`. **Nunca** se muestra `detail`, `title` ni el texto del error HTTP.
- Es Problem Details solo si el cuerpo es un objeto con `code` de texto; lo demás (HTML, vacío, estado 0) va como `null` a `toUserMessage`.
- Un 403 no cierra la sesión: lo trata cada pantalla (HU-11.03 para `INSUFFICIENT_ROLE`).
- Sin reintentos automáticos ni avisos globales: cada pantalla dice su mensaje donde lo marcan los bocetos.
