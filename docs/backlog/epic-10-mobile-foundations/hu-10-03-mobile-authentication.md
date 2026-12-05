# HU-10.03 Autenticación con Supabase en el móvil
MVP · M

Épica: [EP-10](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-10-03-mobile-authentication

**Descripción:** como usuario, quiero iniciar y cerrar sesión desde el celular, para usar la app.

**Criterios de aceptación**
1. `[M]` En el celular, login y cierre de sesión funcionan contra Supabase local; salir pide confirmación; la sesión se guarda en SecureStore y se renueva sola. Con la sesión, una llamada real a la API (`GET /api/v1/me/tenants`) responde 200.
2. `[Unit]` Sin sesión, las rutas de `(app)` redirigen a `(auth)`.
3. `[Unit]` Un 401 de la API cierra la sesión y lleva al login con «Tu sesión terminó. Entra de nuevo» (usa el aviso de 401 de HU-10.04).

**Contrato**
- Rutas: `(auth)/login` sin sesión; `(app)/...` con sesión ([3.8.4](../../mobile-architecture.md#384-navegación)).
- Cliente de la API (HU-10.02): `getToken` devuelve el token de la sesión de Supabase (renovado si venció); `onUnauthorized` cierra la sesión y lleva al login. `getTenantId` sigue en `null` hasta HU-10.05.
- Configuración pública: `EXPO_PUBLIC_SUPABASE_URL`, `EXPO_PUBLIC_SUPABASE_ANON_KEY`, `EXPO_PUBLIC_API_URL`.

**Notas técnicas:** la sesión mide unos 1800 bytes y SecureStore admite unos 2048 por valor: se guarda en trozos. En la web (solo para revisar estilos) se guarda en `localStorage`. Pantallas según los wireframes: «1 · Entrar» sin el enlace «Crear cuenta», y «25 · ¿Salir?» (confirmación). «Salir» vive en la pestaña Academia (HU-01.11); hasta entonces, el botón queda en el inicio provisional. El registro y la pantalla `invite/[token]` pasan a HU-10.07.

**Impacto en documentación:** [3.8](../../mobile-architecture.md) (stack, navegación, desarrollo con el celular contra la API local, tabla de lo que existe).
