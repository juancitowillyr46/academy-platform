Historia: docs/backlog/epic-02-players-guardians/hu-02-01-register-player-with-guardian.md

## Why

HU-02.01 Registrar jugador con su acudiente principal: owner, admin o staff registran un jugador con su acudiente, para poder inscribirlo y cobrarle.

## What Changes

- `POST /players` (OWNER, ADMIN, STAFF): guarda jugador, acudiente principal y vínculo en una transacción.
- Tablas `people`, `players`, `guardians` y `guardian_links`, con RLS.
- Los datos personales quedan ocultos en el historial.
- Puerto en `Tenancy.Contracts` para saber la fecha de hoy de la academia.
- Fuera de alcance: autorización de datos (HU-02.02), consultar jugadores (HU-02.08), otros acudientes (HU-02.03), editar personas.

## Capabilities

### New Capabilities
- `players`: registrar jugadores con su acudiente principal.

### Modified Capabilities

Ninguna.

## Impact

- Módulo People: slice `RegisterPlayer` y entidades. Módulo Tenancy: adaptador de la fecha de la academia. `AuditColumns` pasa a `Shared.Infrastructure`, porque ya la usan dos módulos.
- Base: una migración con cuatro tablas y sus políticas. Agrega la FK de `tenant_members.person_id` a `people`, que ya estaba en el modelo.
- Docs: `conventions.md` 6.2, `data-model.md` 5.4, `security.md` 4.4.
- Contrato: `apps/api/openapi/v1.json` gana una operación.
