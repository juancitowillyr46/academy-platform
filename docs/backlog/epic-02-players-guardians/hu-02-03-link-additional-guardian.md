# HU-02.03 Vincular un acudiente adicional
MVP · S · Depende de: HU-02.01

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

**Descripción:** como admin, quiero agregar un segundo acudiente a un jugador, para que también pueda pagar y recibir avisos.

**Criterios de aceptación**
1. `[Int]` Dado un jugador con acudiente principal, cuando vinculo otro, entonces queda con `isPrimary = false` → 201.
2. `[Int]` Dado un acudiente ya vinculado al mismo jugador, entonces responde 409 `GUARDIAN_ALREADY_LINKED`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/players/{playerId}/guardians` → 201
- Petición: `{ existingGuardianId | firstName, lastName, documentType, documentNumber, phone, email, relationship, receivesNotifications }`
- Errores: 400 `VALIDATION_ERROR` · 409 `GUARDIAN_ALREADY_LINKED`

**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `GUARDIAN_ALREADY_LINKED`.
