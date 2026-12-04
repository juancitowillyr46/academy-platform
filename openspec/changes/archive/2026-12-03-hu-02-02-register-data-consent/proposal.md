Historia: docs/backlog/epic-02-players-guardians/hu-02-02-register-data-consent.md

## Why

HU-02.02 Registrar la autorización de datos: el personal registra la autorización del acudiente para tratar los datos del menor, para cumplir la ley.

## What Changes

- `POST` y `GET /consents`, y `POST /consents/{consentId}/revoke`.
- Tabla `data_consents` con RLS, índice único de vigentes y trigger que solo deja agregar la revocación.
- Fuera de alcance: HEALTH (HU-02.06), soporte escaneado, texto oficial de cada academia, borrar u ocultar datos al revocar.

## Capabilities

### New Capabilities
- `data-consents`: registrar, ver y revocar autorizaciones de datos.

### Modified Capabilities

Ninguna.

## Impact

- Módulo People: slices `RegisterConsent`, `ListConsents` y `RevokeConsent`.
- Base: una migración con la tabla, sus políticas y el trigger.
- Docs: `conventions.md` 6.2, `data-model.md` 5.4, `security.md` 4.4, `open-questions.md`, README de EP-02.
- Contrato: `apps/api/openapi/v1.json` gana tres operaciones.
