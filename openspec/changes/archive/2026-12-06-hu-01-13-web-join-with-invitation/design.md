# Design: HU-01.13 Página web para unirse con una invitación

## Context

HU-01.12 dejó listos `GET /api/v1/invitations/{token}` (vista previa) y `POST .../join` (crea la cuenta confirmada). HU-01.04 dejó `POST .../accept`, que pide sesión. El registro público de Supabase está cerrado (ADR 0033). `Invitations:AcceptUrl` apunta hoy a `http://127.0.0.1:3000/invite`, una web que no existe. El correo dice «Abre este enlace para aceptar» y no cambia.

Verificado antes de proponer:
- Supabase Auth local responde CORS `Access-Control-Allow-Origin: *`, así que la página puede entrar con `POST /auth/v1/token?grant_type=password` y la clave pública, sin librería.
- La API registra `Microsoft.AspNetCore` en `Warning`: las rutas con el token no quedan en los registros de la API.
- `@expo-google-fonts/public-sans` trae los `.ttf` de Public Sans (licencia OFL) en `apps/mobile/node_modules`.

Supuesto, sin verificar: el CORS de Supabase en la nube y el HTTPS del proxy (anotados en pendientes, HU-00.08).

## Goals / Non-Goals

**Goals:** el invitado termina en el navegador (unirse o clave, aceptar) y queda listo para entrar en la app; la página se ve como la app; no guarda ni expone secretos.

**Non-Goals:** la web de la academia (ADR 0018 se revisa al empezarla); enlaces universales o App Links (HU-10.06); recuperar la clave (HU-10.08); detectar si la app está instalada (un navegador no puede).

## Decisions

**Contrato**

| Método y ruta | Sesión | Respuesta | Errores |
|---|---|---|---|
| `GET /invite/{token}` | no | 200 `text/html; charset=utf-8`, el mismo cuerpo para cualquier token | — |
| `GET /invite/assets/{file}` | no | 200 con su tipo (`app.js`, `app.css`, `public-sans-400.ttf`, `-600`, `-700`) | 404 si no está en la lista |
| `GET /invite/assets/config.json` | no | 200 `{ supabaseUrl, publicKey, iosInstallUrl, androidInstallUrl }` (vacío → `null`) | — |

Las tres llevan `X-Content-Type-Options: nosniff` y `Cache-Control: no-store`. La página además lleva `Referrer-Policy: no-referrer` y la CSP:
`default-src 'none'; script-src 'self'; style-src 'self'; font-src 'self'; img-src 'self'; connect-src 'self' {origen de InvitePage:SupabaseUrl}; base-uri 'none'; form-action 'none'; frame-ancestors 'none'`.
Los tres endpoints van con `.AllowAnonymous()` y `.ExcludeFromDescription()`: no entran al OpenAPI.

La página llama a endpoints que ya existen, con sus errores actuales: vista previa (403 `TENANT_SUSPENDED`, 410 `INVITATION_EXPIRED`), unirse (400 `VALIDATION_ERROR`, 409 `ACCOUNT_EXISTS`, 403, 410), aceptar (409 `ALREADY_MEMBER`, 403 `MEMBER_DISABLED`/`TENANT_SUSPENDED`, 410) y Supabase Auth (400 `invalid_credentials`).

**Slice y archivos** (6.1, sin abstracciones nuevas)
- `Modules/Tenancy/.../Features/InvitePage/InvitePageEndpoint.cs`: mapea las tres rutas; los recursos se leen con `Assembly.GetManifestResourceStream` desde una lista fija de nombre → tipo de contenido. No hace falta un paquete nuevo y no hay rutas de archivos que recorrer.
- `Features/InvitePage/InvitePageOptions.cs`: sección `InvitePage` (`SupabaseUrl`, `PublicKey`, `IosInstallUrl`, `AndroidInstallUrl`), validada con `AddValidatedOptions` (si `SupabaseUrl` tiene valor, debe ser una URL absoluta http/https). Todos opcionales: sin ellos la página no arranca y lo dice, la API sí.
- `Features/InvitePage/Assets/index.html`, `app.css`, `app.js`, `public-sans-{400,600,700}.ttf` como `EmbeddedResource` en el `.csproj` de Tenancy.
- `TenancyModule.cs`: `AddValidatedOptions<InvitePageOptions>` y `InvitePageEndpoint.Map(app)`. `Program.cs` no cambia.
- Host `appsettings.json`: `InvitePage` con valores vacíos y `Invitations:AcceptUrl` = `http://localhost:5080/invite`. Local (User Secrets): `InvitePage:SupabaseUrl` = `http://{IP de la LAN}:54321`, `InvitePage:PublicKey` = clave anon local. Para probar en el celular, `AcceptUrl` = `http://{IP de la LAN}:5080/invite` en User Secrets.

**La página** (HTML, CSS y JS sin framework ni build)
- `app.css` copia los tokens de `apps/mobile/global.css` (claro y `prefers-color-scheme: dark`), los radios (14, 18) y los tamaños de texto. Los cuatro colores probados de `brand.tsx` van como clases `brand-1d4ed8`, etc. El script pone la clase si `primaryColor` es uno de ellos; si no, queda el azul.
- `app.js` (módulo, sin dependencias): lee el token de `location.pathname`, pide `config.json` y la vista previa, y muestra una de tres vistas (`hidden` en el HTML):
  - sin cuenta: nombre, celular, clave → `join` → entrar → `accept`;
  - con cuenta: clave → entrar → `accept`;
  - «Listo»: el botón de instalación según `navigator.userAgent` (iPhone/iPad → iOS, Android → Android), o el texto para pedir el enlace.
- Después de `accept` (o de un error), llama a `POST /auth/v1/logout` y borra el token de la variable. El token de acceso solo vive en una variable del módulo. Todo dato de la API se escribe con `textContent`.
- Mensajes en español en el script; los errores `VALIDATION_ERROR` se ponen junto a su campo (`errors.fullName`, `errors.password`, `errors.phone`).
- Botón deshabilitado mientras hay una petición, para no enviar dos veces.

**Pruebas**
- `[Int]` `InvitePageTests` (WebApplicationFactory, como las demás): página con dos tokens (mismo cuerpo, sin token, los encabezados), un recurso conocido y uno desconocido (404), `config.json` con una clave secreta configurada (no aparece, solo las cuatro propiedades) y el enlace del correo (`FakeEmailSender` → su ruta responde la página).
- `[Arq]` `SecretKeyRules` también revisa `.html`, `.js` y `.css`; `InvitePageScriptRules` revisa `app.js`.
- `[M]` Safari de iPhone en la LAN con Supabase local, siguiendo la lista del PR.

## Risks / Trade-offs

- **Fuerza bruta de claves desde la página** → la limitan los límites de Supabase Auth (los mismos que en la app). No se agrega nada propio.
- **Token en la URL** → `no-referrer`, `no-store`, la API no registra rutas; el proxy (HU-00.08) está en pendientes.
- **XSS** → sin datos en el HTML, `textContent`, CSP sin `unsafe-inline`; una regla de arquitectura lo cuida.
- **Sin pruebas automáticas del navegador** → el flujo es `[M]`. Agregar Playwright sería alcance nuevo; se decide aparte si hace falta.
- **CORS de Supabase en la nube** → sin verificar; en pendientes para HU-00.08.
- **`AcceptUrl` local con `localhost`** → en el celular hay que poner la IP de la LAN en User Secrets (como `.env.local` del móvil).
- **Fuentes `.ttf` (~180 KB las tres)** → aceptable para una página que se abre una vez.
