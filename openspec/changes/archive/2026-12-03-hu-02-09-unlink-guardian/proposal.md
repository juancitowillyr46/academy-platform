Historia: docs/backlog/epic-02-players-guardians/hu-02-09-unlink-guardian.md

## Why

HU-02.09 Quitar un acudiente de un jugador: owner o admin quitan un vínculo hecho por error, para que esa persona no figure, ni autorice, ni pague por el jugador.

## What Changes

- `DELETE /players/{playerId}/guardians/{guardianId}` (OWNER, ADMIN) → 204. Borra solo el vínculo.
- No se quita al principal (409 `GUARDIAN_IS_PRIMARY`) ni a quien tiene autorizaciones vigentes sobre el jugador (409 `GUARDIAN_HAS_CONSENTS`).
- `app_api` gana permiso de borrar, solo en `guardian_links`, y la base deja borrar solo a OWNER y ADMIN.
- **Registrar una autorización (HU-02.02) también cambia por dentro:** usa una transacción `Serializable` para no chocar con un borrado al mismo tiempo. Su comportamiento visible no cambia.
- Fuera de alcance: borrar personas (HU-02.11), revocar autorizaciones de forma automática.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `players`: quitar un acudiente.
- `audit-soft-delete`: la base deja borrar de verdad en `guardian_links`.

## Impact

- Módulo People: slice `UnlinkGuardian`; `RegisterConsentHandler` (transacción).
- Base: `database/roles/app_api.sql` (permiso), `database/policies/guardian_links.sql` (política) y una migración.
- Docs: `conventions.md` 6.2, `data-model.md` 5.2 y 5.4, `CLAUDE.md`.
- Contrato: `apps/api/openapi/v1.json` gana una operación.
