# Tasks

## 1. Pruebas primero

- [ ] 1.1 `[Int]` `InvitePageTests`: `GET /invite/{token}` con un token válido y uno desconocido → 200 `text/html`, mismo cuerpo, sin el token, con CSP, `Referrer-Policy`, `Cache-Control` y `nosniff`; un recurso conocido → 200 con su tipo; uno desconocido → 404
- [ ] 1.2 `[Int]` `config.json` con una clave secreta configurada → solo `supabaseUrl`, `publicKey`, `iosInstallUrl`, `androidInstallUrl` (vacíos como `null`) y sin la clave secreta
- [ ] 1.3 `[Int]` Invitar a un miembro → el enlace del correo es `…/invite/{token}` y su ruta responde la página
- [ ] 1.4 `[Arq]` `SecretKeyRules` revisa también `.html`, `.js` y `.css`; `InvitePageScriptRules` rechaza `localStorage`, `sessionStorage`, `document.cookie`, `innerHTML` y `eval` en `app.js`
- [ ] 1.5 Confirmar que las pruebas nuevas fallan

## 2. Endpoint y configuración

- [ ] 2.1 `InvitePageOptions` (sección `InvitePage`, URL validada si tiene valor) y su registro en `TenancyModule`
- [ ] 2.2 `InvitePageEndpoint`: página, recursos de la lista fija y `config.json`, con sus encabezados, `.AllowAnonymous()` y `.ExcludeFromDescription()`; `Map` en `MapTenancyEndpoints`
- [ ] 2.3 Recursos embebidos en el `.csproj` de Tenancy; fuentes Public Sans 400, 600 y 700 (OFL) copiadas de `@expo-google-fonts/public-sans`
- [ ] 2.4 `appsettings.json`: `InvitePage` vacío y `Invitations:AcceptUrl` = `http://localhost:5080/invite`; User Secrets locales (no se versionan)

## 3. La página

- [ ] 3.1 `index.html` con las tres vistas (unirse, aceptar con clave, «Listo») y los mensajes de error, según las pantallas 27 a 29 del canvas
- [ ] 3.2 `app.css` con los tokens de 6.5 (claro y oscuro) y las clases de los cuatro colores probados
- [ ] 3.3 `app.js`: vista previa, unirse, entrar con Supabase, aceptar, cerrar sesión, «Listo» según el sistema; errores en español y junto a su campo; sesión solo en memoria
- [ ] 3.4 Las pruebas de 1.1 a 1.4 pasan; `dotnet build` sin advertencias y `dotnet format --verify-no-changes`

## 4. Prueba manual en el iPhone `[M]`

- [ ] 4.1 Con Supabase local y la API en la LAN: unirse sin cuenta, aceptar con cuenta, clave incorrecta, invitación vencida, academia suspendida, validación, ya miembro, «Listo» con y sin enlaces, claro y oscuro, color verde y uno no probado. Detener Supabase y la API al terminar

## 5. Cierre

- [ ] 5.1 Regenerar `apps/api/openapi/v1.json` (no debe cambiar: la página no entra al OpenAPI)
- [ ] 5.2 Aplicar los impactos en `docs/`: 4.3 de `security.md`, 3.2 de `architecture.md`
- [ ] 5.3 Autorrevisión de aislamiento (8 puntos) y marcar la historia como Hecha en la tabla de EP-01
- [ ] 5.4 `openspec validate --strict`
