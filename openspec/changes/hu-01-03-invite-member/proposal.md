Historia: docs/backlog/epic-01-academies-members/hu-01-03-invite-member.md

## Why

HU-01.03 Invitar a un miembro: el owner o el admin debe poder invitar a una persona por correo, con un rol, para que se una a su academia. Hoy no hay forma de invitar ni de enviar correos.

## What Changes

- Invitar por correo y ver las invitaciones pendientes; solo OWNER y ADMIN.
- Invitar otra vez renueva la invitación. Un miembro, activo o deshabilitado, no se puede invitar.
- Si el correo no sale, no se guarda nada.
- Primer uso del puerto de correo, por SMTP: Mailpit en local y otro proveedor después (Resend es el candidato).
- La base impide dos invitaciones pendientes al mismo correo.
- Fuera de alcance: aceptar (HU-01.04), revocar (HU-01.06), enviar la invitación OWNER (HU-01.09), límite de envíos y conectar Resend.

## Capabilities

### New Capabilities
- `invitations`: invitar a un miembro, renovar y ver las invitaciones pendientes.
- `email-delivery`: envío de correos por un puerto que no depende del proveedor.

### Modified Capabilities
- `audit-soft-delete`: un archivo más con SQL directo permitido, de solo lectura.

## Impact

- Módulo Tenancy (dos slices); `Shared.Contracts` (`IEmailSender`); `Shared.Infrastructure` (`RequireTenantRole`); proyecto nuevo `Providers.Email`, con el paquete MailKit.
- Base: una migración (índice y función) y `database/roles/app_api.sql`. Tabla `tenant_invitations`.
- `supabase/config.toml`: `[mailpit]` pasa a `[local_smtp]`, con `smtp_port`.
- Docs: `architecture.md` 3.2 a 3.4 y 3.7, `security.md` 4.3, `data-model.md` 5.4, `conventions.md` 6.2, `apps/api/CLAUDE.md`.
- Contrato: `apps/api/openapi/v1.json` gana dos operaciones.
