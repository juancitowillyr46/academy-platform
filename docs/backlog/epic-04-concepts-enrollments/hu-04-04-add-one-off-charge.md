# HU-04.04 Agregar un cobro suelto
MVP · S · Depende de: HU-04.01, EP-02

Épica: [EP-04](README.md) · Estado: ver la tabla de la épica

**Descripción:** como admin o staff, quiero cobrar un concepto fuera de la inscripción (uniforme, torneo), para registrar lo que el jugador debe.

**Criterios de aceptación**
1. `[Int]` Dado un jugador y un concepto, cuando creo el cobro, entonces queda PENDING con monto, vencimiento y el acudiente principal como responsable → 201.
2. `[Int]` Dado un monto vacío, entonces usa el precio de lista del concepto.
3. `[Int]` Dado un cambio de acudiente principal (HU-02.04), entonces los cobros pendientes conservan su responsable y un cobro suelto nuevo usa el principal nuevo.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/charges` → 201
- Petición: `{ playerId, conceptId, amount?, dueDate, description? }`
- Respuesta: `{ id, description, amount, dueDate, status, responsibleGuardianId }`
- Errores: 400 `VALIDATION_ERROR` · 404

**Impacto en arquitectura:** —
**Impacto en documentación:** —
