# HU-01.13 Página web para unirse con una invitación
MVP · M · Depende de: HU-01.12

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-01-13-web-join-with-invitation

**Descripción:** como invitado, quiero abrir el enlace de la invitación en el navegador del celular, unirme o escribir mi clave y aceptar ahí mismo, para entrar a la academia sin pegar enlaces en la app.

**Criterios de aceptación**
1. `[Int]` Dado cualquier token, cuando se abre `GET /invite/{token}`, entonces responde 200 con la misma página HTML, sin el token ni datos de la invitación dentro. Lleva estos encabezados: `Content-Security-Policy` estricta (solo scripts, estilos y fuentes propios, `connect-src` limitado a la API y a Supabase Auth, `frame-ancestors 'none'`), `Referrer-Policy: no-referrer`, `Cache-Control: no-store` y `X-Content-Type-Options: nosniff`.
2. `[Int]` Cuando se pide la configuración de la página, entonces responde solo la URL de Supabase Auth para el navegador, la clave pública y los enlaces de instalación de iPhone y Android. Nunca responde la clave secreta.
3. `[Arq]` Los archivos de la página no contienen la clave secreta de Supabase. El script no usa `localStorage`, `sessionStorage`, `document.cookie`, `innerHTML` ni `eval`: la sesión vive solo en memoria y los datos de la API se escriben como texto.
4. `[M]` Dado un correo sin cuenta, cuando el invitado escribe su nombre, su celular (opcional) y su clave, y toca «Unirme a la academia», entonces se une (HU-01.12), entra con ese correo y esa clave, acepta (HU-01.04), cierra la sesión y ve «Listo». El correo viene fijo de la invitación.
5. `[M]` Dado un correo que ya tiene cuenta, cuando escribe su clave y toca «Aceptar invitación», entonces entra, acepta, cierra la sesión y ve «Listo». Con una clave incorrecta ve «Correo o clave incorrectos.» y no se acepta nada.
6. `[M]` Dada una invitación vencida, revocada, usada o desconocida, la página muestra «Esta invitación ya no es válida. Pide una nueva a tu academia.»; dada una academia suspendida, «Esta academia no está disponible.»; dado un miembro deshabilitado, «Tu acceso a esta academia está deshabilitado. Habla con tu academia.». Los errores de validación de la API se muestran en español junto a su campo.
7. `[M]` «Listo» muestra el correo y el botón «Instalar PlayerTech», que lleva a la tienda del sistema del celular. Si ese enlace no está configurado, muestra «Pide al dueño de tu academia el enlace para instalar PlayerTech». Si ya era miembro (`ALREADY_MEMBER`), muestra «Ya eres parte de esta academia» con lo mismo.
8. `[M]` La página usa los estilos de la app (6.5): Public Sans servida por la API, los mismos colores, tamaños y radios, claro u oscuro según el celular, y el color de la academia si es uno de los cuatro probados (si no, el azul de PlayerTech). Se probó en Safari de iPhone.
9. `[Int]` El enlace del correo de invitación apunta a la página (`Invitations:AcceptUrl` = `{API}/invite`), con el mismo texto del correo.

**Contrato**
- `GET /invite/{token}` (sin sesión) → 200 `text/html`. No va en el OpenAPI: es una página, no parte de la API.
- `GET /invite/assets/{archivo}` (sin sesión) → 200: script, estilos y fuentes de la página. Archivo desconocido → 404.
- `GET /invite/assets/config.json` (sin sesión) → 200 `{ supabaseUrl, publicKey, iosInstallUrl, androidInstallUrl }`. Los enlaces vacíos van como `null`.
- La página usa endpoints que ya existen: `GET /api/v1/invitations/{token}` y `POST /api/v1/invitations/{token}/join` (HU-01.12) y `POST /api/v1/invitations/{token}/accept` (HU-01.04). Supabase Auth se llama directo: `POST /auth/v1/token?grant_type=password` y `POST /auth/v1/logout`, con la clave pública.

**Notas técnicas:**
- Es una página mínima: HTML, CSS y JavaScript sin framework ni build. Va como recursos del módulo `Tenancy` y la publica `MapTenancyEndpoints`, así que `Program.cs` no cambia.
- La configuración (`InvitePage:SupabaseUrl`, `InvitePage:PublicKey`, `InvitePage:IosInstallUrl`, `InvitePage:AndroidInstallUrl`) viene de User Secrets en local y de variables de entorno en el servidor, como el resto. Solo lleva valores públicos.
- La página no puede saber si la app está instalada. Al abrir PlayerTech, el usuario entra con su correo y su clave.
- Con un dominio y una build de tienda (HU-10.06), la misma ruta `/invite/{token}` podrá abrir la app directamente con enlaces universales.

**Impacto en arquitectura:** ADR 0034 (página web mínima servida por la API para el enlace de invitación); `SecretKeyRules` también revisa los archivos de la página.
**Impacto en documentación:** [4.3](../../security.md) (página de invitación y sus encabezados), [3.2](../../architecture.md) (página en `Tenancy`), [pendientes](../../open-questions.md) (enlaces de instalación; revisar ADR 0018 al empezar la web).
