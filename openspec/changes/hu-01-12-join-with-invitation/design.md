## Context

Comprobado en Supabase local (después se borraron las cuentas y se restauró la configuración): la API de administración de Auth crea la cuenta confirmada con `user_metadata`, responde `email_exists` (422) con el correo repetido aunque cambien mayúsculas y `weak_password` con menos de 6 caracteres; la clave pública recibe 403 en ella. Hoy `POST /auth/v1/signup` con la clave pública crea cuentas (200); con `enable_signup = false` responde `signup_disabled`, y siguen funcionando la creación por administración y la entrada de usuarios existentes.

Sin comprobar: la imagen de Postgres de las pruebas de integración trae un `auth.users` antiguo; falta ver que tenga `raw_user_meta_data` (si no, se agrega en `DatabaseFixture` como ya se hizo con `email_confirmed_at`).

## Goals / Non-Goals

**Goals:** que el invitado sin cuenta cree la suya desde la invitación y nadie cree cuentas fuera de una invitación.

**Non-Goals:** pantallas (HU-10.07), recuperar la clave (HU-10.08), límite de intentos, editar el perfil.

## Contrato

`GET /api/v1/invitations/{token}` (sin sesión)
- 200: `{ academyName, primaryColor, role, email, hasAccount }` (`primaryColor` puede ser null).
- 403 `TENANT_SUSPENDED` · 410 `INVITATION_EXPIRED`.

`POST /api/v1/invitations/{token}/join` (sin sesión)
- Petición: `{ fullName, phone?, password }`.
- 200: `{ email }`. Es una acción (6.2): no crea un recurso que se consulte, por eso no es 201.
- 400 `VALIDATION_ERROR` · 403 `TENANT_SUSPENDED` · 409 `ACCOUNT_EXISTS` · 410 `INVITATION_EXPIRED`.

## Decisions

- **Dos pasos internos:** unirse solo crea la cuenta; el móvil entra y acepta con HU-01.04. La base sigue actuando solo para el usuario de la sesión. Alternativa descartada: que la API acepte por el usuario (función con el usuario como parámetro).
- **Función `preview_invitation(p_token_hash)`:** `security definer`, `search_path = ''`, solo la ejecuta `app_api`; solo lee. Devuelve `result` (`VALID`, `INVITATION_EXPIRED`, `TENANT_SUSPENDED`), nombre y color de la academia, rol, correo y `has_account` (`auth.users` con el mismo correo, sin distinguir mayúsculas). Sin token ni hash. La usan los dos slices.
- **Puerto `IUserAccounts`** en `Shared.Contracts` (6.1: servicio externo detrás de un puerto, como `IEmailSender`): `TryCreateConfirmedAsync(NewUserAccount, ct)` → `false` si el correo ya tiene cuenta.
- **Adaptador `SupabaseUserAccounts`** en `Providers.Supabase`: `HttpClient` tipado, `POST {Issuer}/admin/users` con `apikey` = clave secreta, `email_confirm: true` y `user_metadata` (`full_name`, `phone`). `email_exists` → `false`; otro error → excepción (500). Opción `SupabaseAuth:SecretKey`, opcional al arrancar (las pruebas de integración usan un doble); si falta al usarla, excepción. Solo User Secrets o variable de entorno.
- **Correo:** siempre el de la invitación; la petición no lo trae.
- **Validación (FluentValidation):** `fullName` 1–100 sin caracteres de control; `phone` opcional `^\+[0-9]{8,15}$` (misma regla que People); `password` 8–72 (72 es el límite de bcrypt de Auth).
- **Perfil en `accept_invitation`:** después de crear la membresía inserta `profiles` desde `auth.users.raw_user_meta_data` si hay `full_name`; `on conflict do nothing`. Un celular que no cumpla el formato queda null (el usuario puede cambiar su metadata con la clave pública). `profiles` no lleva filas en `audit_logs`; `created_by`/`updated_by` = el usuario, dentro de la excepción ya aprobada de esta función.
- **Registro cerrado:** `supabase/config.toml` con `enable_signup = false` y `minimum_password_length = 8`; la nube queda en pendientes.
- **Sin sesión:** `AllowAnonymous` en los dos endpoints. Un token de 32 bytes aleatorios no se adivina; el límite de intentos queda fuera.

## Archivos

- `Modules/Tenancy/Features/PreviewInvitation/*`, `Features/JoinWithInvitation/*`, `TenancyModule.cs`.
- `Shared.Contracts/IUserAccounts.cs`, `NewUserAccount.cs`.
- `Providers.Supabase/SupabaseUserAccounts.cs`, `SupabaseAuthOptions.cs`, registro en sus extensiones.
- `database/functions/preview_invitation.sql`, `accept_invitation.sql`, `database/roles/app_api.sql`, `RawSqlRules.cs`, `supabase/config.toml`.

## Migration Plan

Migración `AddJoinWithInvitation`: crea `preview_invitation` y vuelve a ejecutar `accept_invitation.sql`. `Down` quita `preview_invitation`; `accept_invitation` se queda en su versión nueva (compatible: solo agrega el perfil). Después se ejecuta `roles/app_api.sql`.

## Risks / Trade-offs

- [La app se cierra entre crear la cuenta y aceptar] → la invitación sigue abierta; el usuario entra y acepta desde «Sin academia».
- [La clave secreta se filtra] → da control total de Auth. Solo en el servidor, un solo adaptador, prueba de arquitectura; en la nube, variable de entorno (pendientes).
- [La nube sigue con el registro abierto] → pendientes, antes de HU-00.08.
- [Muchas cuentas creadas con un token robado] → una sola por correo; el token es de un solo correo.
