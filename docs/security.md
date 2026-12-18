# 4. Multi-tenancy y seguridad

## 4.1 Barreras

| Barrera | Pregunta | Implementación |
|---|---|---|
| B1 Acceso a la base | ¿Quién puede hablar con la base? | RLS activo en todas las tablas; contraseña de Postgres solo en la API |
| B2 Autenticación | ¿Quién eres? | `JwtBearer` valida firma (JWKS), emisor, audiencia, expiración. `MapInboundClaims = false` |
| B3 Contexto del tenant | ¿A qué academia entras y tienes derecho? | Filtro en el grupo de rutas `/tenants/{tenantId}`: membresía activa + tenant activo → `ITenantContext`. Si no: 404. La membresía se lee con la función `resolve_tenant_access(p_tenant_id)` (`security definer`, `database/functions/`), que toma el usuario de la sesión (`auth.uid()`), no de un parámetro; B3 corre antes de conocer la academia de la sesión. `GET /me/tenants` no lleva academia en la ruta: usa `list_my_tenants()`, sin parámetros y de solo lectura, que devuelve solo las academias activas del usuario de la sesión |
| B4 Filtro en la aplicación | ¿Cada consulta respeta el tenant? | Filtro global de EF Core para toda `ITenantEntity` + interceptor de `SaveChanges` (asigna y protege `TenantId`) |
| B5 Políticas en la base | Si la aplicación falla, ¿la base protege? | Políticas RLS (`database/policies/`, solo `to app_api`) con `is_member` / `has_role`, la academia de la ruta (`app.tenant_id`) y el usuario de la sesión (`auth.uid()`). Un interceptor de conexión fija `request.jwt.claims`, `request.jwt.claim.sub` y `app.tenant_id` al abrir cada conexión y los borra al cerrarla; no cambia de rol (`app_api` conserva sus privilegios mínimos) |

Principios: una sola puerta; identidad y tenant desde el servidor; una sola fuente del tenant por request; fallar cerrado; seguro por defecto; defensa en profundidad; probarlo con tests de aislamiento.

Puntos de fuga a vigilar: archivos (carpeta por tenant), caché (clave con tenant), tareas del worker (tenant explícito por tarea), `IgnoreQueryFilters()` y SQL crudo, reportes, logs, vistas sin `security_invoker`, vistas materializadas.

## 4.2 Requisitos de conexión

- La API se conecta con un rol propio (`app_api`, `noinherit`, `grant authenticated`), nunca con `postgres`.
- Conexión directa o pooler en *session mode* (no *transaction mode*). Motivo: la API fija el usuario (`request.jwt.claims`) y la academia de la ruta (`app.tenant_id`) en la sesión de Postgres al abrir cada conexión (HU-00.05); en *transaction mode* (Supavisor, puerto 6543) esos valores podrían quedar en otra conexión del servidor.
- La cadena de conexión nunca lleva `No Reset On Close=true`: la API se niega a arrancar si la tiene, porque el reset de Npgsql al devolver la conexión al pool es el respaldo de la limpieza del contexto de sesión.
- Si una conexión o una transacción se abre antes del filtro de membresía (B3), la sesión no tiene academia y las políticas devuelven cero filas: falla cerrado, sin fuga. El código de las funcionalidades accede a la base solo después de B3.
- Migraciones con un usuario distinto al de ejecución.

## 4.3 Usuarios, tenants y membresías

- Un correo = un usuario en `auth.users`. El acceso a cada academia es una fila en `tenant_members`.
- **Apertura de academia:** dos caminos, ambos con `create_tenant`, función interna de la base que crea el tenant y la membresía (o invitación) OWNER. `app_api` no la ejecuta directamente:
  - **Por el operador (MVP, HU-01.01):** el administrador de plataforma crea la academia con el correo del owner; si el owner no tiene una cuenta con correo confirmado, queda una invitación OWNER de 7 días (el administrador la envía o reenvía con `renew_owner_invitation`, HU-01.09, sin obtener acceso a la academia). La API exige `platform_admins` antes de leer los datos y `create_platform_tenant` lo repite en la base.
  - **Autorregistro (Post-MVP, HU-01.08):** el owner crea su cuenta en Supabase Auth, confirma el correo, inicia sesión y registra su academia; recibe la prueba gratis del plan de autorregistro.
- **Invitación:** owner o admin invita (correo + rol) → el invitado inicia sesión o, si no tiene cuenta, se une (HU-01.12) → acepta (token válido, no vencido, no usado, correo confirmado y coincidente, academia activa) → se crea la membresía. Lo hace `accept_invitation` para el usuario de la sesión; nunca cambia una membresía existente (una invitación no devuelve un acceso quitado). Una invitación OWNER solo la crea el alta de la academia: RLS impide a los miembros crearla, cambiarla o convertir otra en OWNER. Invitar nunca crea usuarios en Auth. **Unirse con una invitación** (HU-01.12, ADR 0033): sin sesión, `preview_invitation` muestra la academia, el rol, el correo y si ya tiene cuenta; unirse crea la cuenta ya confirmada con el correo de la invitación (nunca uno de la petición), el nombre, el celular y la contraseña que elige el invitado, y no acepta: después se entra con esa clave y se acepta, así la base actúa solo para el usuario de la sesión. `accept_invitation` crea el perfil con esos datos. El registro público de Supabase Auth está cerrado (`enable_signup = false`): las cuentas nacen solo de una invitación. La clave secreta de Supabase solo la usa el adaptador de cuentas, en el servidor. Invitar otra vez renueva la invitación y anula el enlace anterior. Un miembro no se invita de nuevo: si está deshabilitado, se reactiva. **Página de invitación** (HU-01.13, ADR 0034): el enlace del correo abre `/invite/{token}`, una página mínima que sirve la API. Ahí el invitado se une o escribe su clave, entra con Supabase Auth usando la clave pública, acepta y cierra la sesión; la sesión vive solo en memoria. La página es la misma para cualquier token y no lleva datos de la invitación: el script los pide a la API y los escribe como texto. Encabezados: CSP estricta (sin scripts ni estilos en línea, `connect-src` solo a la API y a Supabase Auth, `frame-ancestors 'none'`), `Referrer-Policy: no-referrer`, `Cache-Control: no-store` y `nosniff`. Su configuración (`/invite/assets/config.json`) solo tiene valores públicos; las pruebas de arquitectura revisan que sus archivos no tengan la clave secreta ni usen almacenamiento del navegador, `innerHTML` o `eval`. La API pregunta si un correo ya es miembro con `member_status_by_email`, que solo responde a OWNER y ADMIN sobre la academia de la sesión. El token va solo en el correo; la base guarda su SHA-256.
- **Login:** una membresía → entra directo; varias → selector; ninguna → pantalla sin academia o invitaciones pendientes.
- **Quitar o devolver acceso:** solo el OWNER cambia la membresía a `DISABLED` o `ACTIVE`; la cuenta no se toca. El trigger `guard_tenant_member` impide dejar la academia sin un OWNER activo y cambiar el usuario o la academia de una membresía. OWNER y ADMIN ven nombres y correos con `tenant_member_identities`, solo de la academia de la sesión.
- **Datos del emisor del recibo (HU-05.08):** STAFF no lee `tenant_legal_profiles`. La función `receipt_issuer` da a OWNER, ADMIN y STAFF de la academia de la sesión solo lo que muestra un recibo (nombre, razón social, identificación, dirección, municipio, teléfono, correo y pie), nunca el régimen ni el contrato de transmisión.
- **Nombre de la academia:** solo su OWNER lo cambia (HU-01.10). La política `tenants_update` lo exige en la base, y `app_api` tiene `UPDATE` en `tenants` solo sobre `name`, `updated_at` y `updated_by` (permiso de columna, en `database/roles/app_api.sql`): la zona horaria, la moneda, la dirección web y el estado los cambia la plataforma (ADR 0031). El cambio queda en `audit_logs`.
- **Administrador de plataforma:** definido por `platform_admins` (nunca por "no tener tenant"). El primero se inserta directamente en la base. Opera sobre los tenants, no dentro de ellos; para soporte usa una membresía explícita.

## 4.4 Protección de datos (Colombia)

> No es asesoría legal; validar con un especialista antes de manejar datos reales.

- Ley 1581 de 2012 y Decreto 1377 de 2013 (compilado en el Decreto 1074 de 2015).
- **La academia es responsable** del tratamiento; **la plataforma es encargada**. Se requiere contrato de transmisión. En el MVP es un contrato firmado y el operador registra su versión y fecha en `tenant_legal_profiles.dpa_accepted_version`; con el autorregistro (HU-01.08) la aceptación se registra en `agreement_acceptances`. Lo registra a mano, en la base, después de que el owner guarde sus datos legales; el trigger `guard_tenant_legal_profile` impide que la API lo escriba. Los datos legales los ven OWNER y ADMIN y los guarda solo OWNER (HU-01.07).
- **Menores:** autorización del representante legal, interés superior del menor, mínimo necesario. Registro en `data_consents`: por un menor autoriza un acudiente vinculado; un adulto, o quien no tiene fecha de nacimiento guardada, autoriza por sí mismo. Revocar guarda la fecha, sin borrar ni ocultar datos (HU-02.02). El historial (`audit_logs`) no guarda datos personales de `people`, `guardians` ni `players`: solo el autor, la fecha y los campos (`[AuditIgnore]`, HU-02.01). VIEWER busca jugadores solo por nombre y ve la ficha sin documento ni celulares: los oculta la API; la base todavía le deja leer esas filas (HU-02.08).
- **Datos sensibles (salud):** opcionales, autorización propia, no condicionar la inscripción. Tabla `person_health` con acceso solo OWNER y ADMIN.
- **Imágenes de menores:** autorización con propósito `IMAGES`.
- **Servidores en el exterior:** Supabase actúa como encargado; Estados Unidos figura en la lista de países con nivel adecuado de la SIC.
- **RNBD:** obligatorio solo con activos ≥ 100.000 UVT (probablemente no aplica).
- Seguir el Proyecto de Ley Estatutaria 282 de 2026 Cámara (reforma de la Ley 1581).

## 4.5 Marca blanca y subdominios

- Configuración única: DNS `*.tuapp.com` → VPS; certificado comodín en Traefik (validación DNS).
- Cada academia funciona automáticamente con su slug: `los-pumas.tuapp.com`.
- El frontend lee el subdominio → `GET /api/v1/public/branding?host=...` → aplica logo y colores → login → verifica membresía.
- El subdominio no da permisos.
- Dominio propio (plan superior): CNAME de la academia + verificación + certificado.
- Slugs reservados: `www`, `api`, `app`, `admin`, `platform`, `mail`, `static`.
- Correos de Auth con marca: *Send Email Hook* de Supabase.
