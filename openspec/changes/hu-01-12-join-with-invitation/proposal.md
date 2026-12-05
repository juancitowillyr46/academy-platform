Historia: docs/backlog/epic-01-academies-members/hu-01-12-join-with-invitation.md

## Why

HU-01.12 Unirse a una academia con una invitación: el invitado sin cuenta debe crearla desde la invitación, eligiendo su contraseña, para entrar a la academia sin pasos extra. Hoy no hay registro en la app y Supabase sí acepta cuentas con la clave pública, fuera de cualquier invitación.

## What Changes

- `GET /api/v1/invitations/{token}` (sin sesión): vista previa de la invitación.
- `POST /api/v1/invitations/{token}/join` (sin sesión): crea la cuenta confirmada con el correo de la invitación. Después el móvil entra y acepta con HU-01.04.
- `accept_invitation` crea el perfil con el nombre y el celular de la cuenta, si no existe.
- Puerto de cuentas en `Shared.Contracts` con su adaptador en `Providers.Supabase`, el único que usa la clave secreta (ADR 0033).
- Registro público de Supabase Auth cerrado y contraseña mínima de 8.
- Fuera de alcance: las pantallas (HU-10.07), recuperar la clave (HU-10.08) y un límite de intentos.

## Capabilities

### New Capabilities
Ninguna.

### Modified Capabilities
- `invitations`: vista previa, unirse y perfil al aceptar.
- `supabase-authentication`: registro público cerrado; cuentas creadas por el servidor.
- `architecture-rules`: la clave secreta solo en el adaptador de cuentas.
- `audit-soft-delete`: un handler más con SQL directo que solo lee (la vista previa, que también usa unirse).

## Impact

- Módulo Tenancy: slices `PreviewInvitation` y `JoinWithInvitation`. `Shared.Contracts`: puerto de cuentas. `Providers.Supabase`: adaptador y su opción de clave.
- Base: una migración (función `preview_invitation` y nueva versión de `accept_invitation`), `database/roles/app_api.sql`. Sin tablas ni políticas nuevas.
- `supabase/config.toml`: `enable_signup = false`, `minimum_password_length = 8`.
- Docs: `security.md` 4.3, `architecture.md` 3.2, `data-model.md` 5.4, `conventions.md` 6.2 (`ACCOUNT_EXISTS`), `open-questions.md`, `.claude/agents/tenant-isolation-reviewer.md` (punto 8).
- Contrato: `apps/api/openapi/v1.json` gana dos operaciones.
