# invitation-page Specification

## Purpose

La página web que abre el enlace de invitación: el invitado se une o escribe su clave, acepta y queda listo para entrar en la app, sin que la página guarde ni exponga secretos.

## Requirements

### Requirement: Página de invitación con encabezados seguros
La API SHALL servir en `GET /invite/{token}`, sin sesión, la misma página HTML para cualquier token, sin el token ni datos de la invitación dentro, con CSP estricta (`default-src 'none'`, scripts, estilos y fuentes propios, `connect-src` limitado a la API y a Supabase Auth, `frame-ancestors 'none'`, `base-uri 'none'`, `form-action 'none'`), `Referrer-Policy: no-referrer`, `Cache-Control: no-store` y `X-Content-Type-Options: nosniff`.

#### Scenario: [Int] La página responde igual para cualquier token y con sus encabezados
- **WHEN** se pide `GET /invite/{token}` con un token válido y con uno desconocido
- **THEN** ambas responden 200 `text/html` con el mismo cuerpo, sin el token, y con los cuatro encabezados de seguridad

### Requirement: Configuración pública de la página
La API SHALL responder en `GET /invite/assets/config.json` solo `supabaseUrl`, `publicKey`, `iosInstallUrl` y `androidInstallUrl` (los enlaces vacíos como `null`), y nunca la clave secreta de Supabase.

#### Scenario: [Int] La configuración trae solo valores públicos
- **WHEN** se pide la configuración con una clave secreta configurada en el servidor
- **THEN** responde 200 con esas cuatro propiedades y el cuerpo no contiene la clave secreta

### Requirement: Archivos de la página sin secretos ni almacenamiento
Los archivos de la página SHALL NOT contener la clave secreta de Supabase, y su script SHALL NOT usar `localStorage`, `sessionStorage`, `document.cookie`, `innerHTML` ni `eval`.

#### Scenario: [Arq] Las reglas revisan los archivos de la página
- **WHEN** corren las pruebas de arquitectura
- **THEN** `SecretKeyRules` revisa también `.html`, `.js` y `.css` de la página, y una regla rechaza esas APIs del navegador en su script

### Requirement: Unirse desde la página
La página SHALL, para un correo sin cuenta, pedir nombre, celular opcional y clave con el correo fijo de la invitación, unirse (HU-01.12), entrar con esa clave, aceptar (HU-01.04), cerrar la sesión y mostrar «Listo».

#### Scenario: [M] Invitado sin cuenta se une y acepta
- **WHEN** el invitado llena el formulario y toca «Unirme a la academia»
- **THEN** queda como miembro de la academia, la sesión se cierra y ve «Listo»

### Requirement: Aceptar con la clave desde la página
La página SHALL, para un correo con cuenta, pedir solo la clave, entrar, aceptar, cerrar la sesión y mostrar «Listo»; con una clave incorrecta SHALL mostrar «Correo o clave incorrectos.» sin aceptar nada.

#### Scenario: [M] Invitado con cuenta acepta con su clave
- **WHEN** escribe su clave correcta y toca «Aceptar invitación», y luego lo intenta con una incorrecta en otra invitación
- **THEN** con la correcta queda como miembro y ve «Listo»; con la incorrecta ve el mensaje y la invitación sigue sin usar

### Requirement: Mensajes de invitación no válida y de validación
La página SHALL mostrar en español: «Esta invitación ya no es válida. Pide una nueva a tu academia.» (410), «Esta academia no está disponible.» (403 `TENANT_SUSPENDED`), «Tu acceso a esta academia está deshabilitado. Habla con tu academia.» (`MEMBER_DISABLED`) y los errores de validación de la API junto a su campo.

#### Scenario: [M] Invitación vencida, academia suspendida y validación
- **WHEN** abre una invitación vencida, la de una academia suspendida, y envía una clave de menos de 8 caracteres
- **THEN** ve cada mensaje, y el de la clave junto a su campo

### Requirement: Pantalla «Listo» con instalación
«Listo» SHALL mostrar el correo y «Instalar PlayerTech» con el enlace de la tienda del sistema del celular; sin enlace configurado SHALL mostrar «Pide al dueño de tu academia el enlace para instalar PlayerTech». Con `ALREADY_MEMBER` SHALL mostrar «Ya eres parte de esta academia» con lo mismo.

#### Scenario: [M] Listo con y sin enlace de instalación
- **WHEN** termina con los enlaces configurados y luego sin ellos
- **THEN** ve el botón que lleva a la tienda de su sistema, y después el texto para pedir el enlace

### Requirement: Estilos de la app
La página SHALL usar los estilos de la app (6.5): Public Sans servida por la API, los mismos colores, tamaños y radios, claro u oscuro según el celular, y el color de la academia si es uno de los cuatro probados (si no, el azul de PlayerTech).

#### Scenario: [M] La página se ve como la app en Safari de iPhone
- **WHEN** se abre en Safari de iPhone en modo claro y oscuro, con una academia de color verde y otra de color no probado
- **THEN** se ve con la tipografía y los colores de la app, verde en la primera y azul en la segunda

### Requirement: El correo de invitación lleva a la página
`Invitations:AcceptUrl` SHALL apuntar a `{API}/invite`, de modo que el enlace del correo abra la página, con el mismo texto del correo.

#### Scenario: [Int] El enlace del correo abre la página
- **WHEN** se invita a un miembro con la configuración del host
- **THEN** el correo enviado lleva un enlace `…/invite/{token}` y ese enlace responde la página
