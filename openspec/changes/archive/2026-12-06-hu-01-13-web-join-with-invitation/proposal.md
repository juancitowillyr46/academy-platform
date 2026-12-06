Historia: [docs/backlog/epic-01-academies-members/hu-01-13-web-join-with-invitation.md](../../../docs/backlog/epic-01-academies-members/hu-01-13-web-join-with-invitation.md)

# Proposal: HU-01.13 Página web para unirse con una invitación

## Why

El invitado abre el enlace de la invitación en el navegador del celular. Hoy ese enlace no lleva a ningún lugar útil: con la app, tendría que instalarla, abrirla, pegar el enlace y crear la cuenta. Con esta página se une o escribe su clave y acepta ahí mismo, y después entra a PlayerTech con su correo y su clave (ADR 0034). Reemplaza a HU-10.07, que queda descartada.

## What Changes

- Nueva página `GET /invite/{token}`: HTML, CSS y JavaScript sin framework ni build, servidos por la API como recursos del módulo `Tenancy`. Tiene tres pantallas: unirse (sin cuenta), aceptar con la clave (ya tiene cuenta) y «Listo».
- Nuevos `GET /invite/assets/{archivo}` (script, estilos y fuentes Public Sans) y `GET /invite/assets/config.json` (solo valores públicos: URL de Supabase Auth para el navegador, clave pública y enlaces de instalación).
- Encabezados de seguridad en la página: CSP estricta, `Referrer-Policy: no-referrer`, `Cache-Control: no-store`, `nosniff`.
- La página solo usa endpoints que ya existen: vista previa y unirse (HU-01.12), aceptar (HU-01.04) y Supabase Auth (entrar con clave y cerrar sesión) con la clave pública. La sesión vive solo en memoria y se cierra al aceptar.
- Configuración nueva `InvitePage` (opciones validadas, valores vacíos por defecto). `Invitations:AcceptUrl` apunta a `{API}/invite`.
- `SecretKeyRules` también revisa los archivos de la página. Una regla nueva prohíbe almacenamiento del navegador, `innerHTML` y `eval` en su script.
- Sin tablas, sin migración, sin cambios en `Program.cs` ni en el OpenAPI.

## Capabilities

### New Capabilities
- `invitation-page`: la página web del enlace de invitación, que sirve la API: sus encabezados, su configuración pública y su flujo de unirse o aceptar.

### Modified Capabilities
(ninguna)

## Impact

- Módulo `Tenancy`: slice `Features/InvitePage/` (endpoint, opciones, recursos embebidos). Usa por HTTP los endpoints de invitaciones que ya existen.
- Host: `appsettings.json` (`InvitePage` vacío, `Invitations:AcceptUrl`). Los valores locales van en User Secrets.
- Pruebas: integración (página, recursos, configuración), arquitectura (`SecretKeyRules`, reglas del script). El flujo en el navegador es manual `[M]` en Safari de iPhone.
- Documentación: [4.3](../../../docs/security.md) (página de invitación y sus encabezados), [3.2](../../../docs/architecture.md) (página en `Tenancy`), [pendientes](../../../docs/open-questions.md). ADR 0034 ya está en [decisiones](../../../docs/decisions.md).
- Delicada (seguridad): necesita la revisión del Product Owner en el PR.
