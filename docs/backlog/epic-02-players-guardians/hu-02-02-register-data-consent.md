# HU-02.02 Registrar la autorización de datos
MVP · S · Depende de: HU-02.01

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

**Descripción:** como admin o staff, quiero registrar la autorización del acudiente para tratar los datos del menor, para cumplir la ley.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente vinculado al jugador, cuando registra la autorización GENERAL, entonces se guardan quién autoriza, sobre quién, propósito, versión del texto, canal y fecha → 201.
2. `[Int]` Dado un acudiente no vinculado al jugador, entonces responde 409 `GUARDIAN_NOT_LINKED`.
3. `[Int]` Dada una revocación, entonces se registra `revoked_at`; el registro no se borra.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/consents` → 201
- Petición: `{ subjectPersonId, grantedByPersonId, purpose, policyVersion, channel }`
- `POST /api/v1/tenants/{tenantId}/consents/{consentId}/revoke` → 200
- Errores: 400 `VALIDATION_ERROR` · 409 `GUARDIAN_NOT_LINKED`

**Notas técnicas:** tabla `data_consents`. El móvil la registra en el mismo flujo del registro rápido (dos llamadas).
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `GUARDIAN_NOT_LINKED`.
