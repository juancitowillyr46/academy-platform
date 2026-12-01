# HU-02.01 Registrar jugador con su acudiente principal
MVP · M · Depende de: EP-01

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

**Descripción:** como admin o staff, quiero registrar un jugador junto con su acudiente principal, para poder inscribirlo y cobrarle.

**Criterios de aceptación**
1. `[Int]` Dado un jugador con fecha de nacimiento y un acudiente nuevo, cuando registro, entonces se crean las dos personas, sus roles y el vínculo principal → 201.
2. `[Int]` Dado un acudiente que ya existe en la academia (mismo tipo y número de documento), entonces se reutiliza y no se duplica.
3. `[Unit]` Dado un jugador sin fecha de nacimiento, entonces responde 400 `VALIDATION_ERROR`.
4. `[Int]` Dado un jugador adulto, cuando se registra como su propio acudiente (`SELF`), entonces se crea una sola persona con ambos roles.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/players` → 201 + `Location`
- Petición: `{ player: { firstName, lastName, birthDate, documentType, documentNumber }, guardian: { existingGuardianId | firstName, lastName, documentType, documentNumber, phone, email }, relationship }`
- Respuesta: `{ playerId, guardianId, relationship, isPrimary: true }`
- Errores: 400 `VALIDATION_ERROR` · 409 `DOCUMENT_ALREADY_EXISTS` (jugador ya registrado)

**Notas técnicas:** tablas `people`, `players`, `guardians`, `guardian_links`. Todo en una transacción.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `DOCUMENT_ALREADY_EXISTS`.
