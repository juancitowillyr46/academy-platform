Historia: docs/backlog/epic-01-academies-members/hu-01-09-send-owner-invitation.md

## Why

HU-01.09 Enviar la invitación del owner: el administrador de plataforma debe poder enviar la invitación OWNER para que el owner entre. Hoy se crea sin enviarse y el administrador no puede leerla ni cambiarla.

## What Changes

- `POST /api/v1/platform/tenants/{id}/owner-invitation/send`, solo para administradores de plataforma. También sirve para reenviar.
- Función de la base que renueva la invitación y escribe el historial.
- Fuera de alcance: envío automático al crear, corregir el correo del owner y aceptar (HU-01.04).

## Capabilities

### New Capabilities
Ninguna.

### Modified Capabilities
- `invitations`: envío de la invitación OWNER por la plataforma.
- `audit-soft-delete`: segunda función que escribe `audit_logs` y un archivo más con SQL directo permitido.

## Impact

- Módulo Tenancy: slice `SendOwnerInvitation`; el token y el correo de `InviteMember` pasan a `Domain/` porque los usan dos slices.
- Base: una migración (función) y `database/roles/app_api.sql`. Sin cambios de tablas ni de políticas.
- Docs: `security.md` 4.3, `architecture.md` 3.2, `data-model.md` 5.2 y 5.4, `conventions.md` 6.2, `CLAUDE.md`.
- Contrato: `apps/api/openapi/v1.json` gana una operación.
