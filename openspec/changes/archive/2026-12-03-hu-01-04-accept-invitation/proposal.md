Historia: docs/backlog/epic-01-academies-members/hu-01-04-accept-invitation.md

## Why

HU-01.04 Aceptar una invitación: el invitado debe poder aceptar la invitación para tener acceso a la academia. Hoy las invitaciones se envían, pero no se pueden aceptar.

## What Changes

- `POST /api/v1/invitations/{token}/accept`, para un usuario con sesión.
- Función de la base que crea la membresía, marca la invitación y escribe el historial.
- Fuera de alcance: la pantalla del enlace, crear `profiles` y rechazar invitaciones.

## Capabilities

### New Capabilities
Ninguna.

### Modified Capabilities
- `invitations`: aceptar una invitación.
- `audit-soft-delete`: tercera función que escribe `audit_logs` y un archivo más con SQL directo permitido.

## Impact

- Módulo Tenancy: slice `AcceptInvitation`; `InvitationToken` expone el cálculo del hash.
- Base: una migración (función) y `database/roles/app_api.sql`. Sin cambios de tablas ni de políticas.
- Docs: `security.md` 4.3, `architecture.md` 3.2, `data-model.md` 5.2 y 5.4, `conventions.md` 6.2, `open-questions.md`, `CLAUDE.md`.
- Contrato: `apps/api/openapi/v1.json` gana una operación.
