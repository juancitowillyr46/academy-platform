# HU-04.03 Inscribir jugador con paquete o conceptos sueltos
MVP · M · Depende de: HU-04.02, EP-02

Épica: [EP-04](README.md) · Estado: ver la tabla de la épica

**Descripción:** como admin o staff, quiero inscribir a un jugador, para que se le generen sus cobros.

**Criterios de aceptación**
1. `[Int]` Dado un paquete, cuando inscribo, entonces los conceptos mensuales quedan como ítems recurrentes (con precio promocional, precio regular y último periodo de promoción) y los únicos como cobros PENDING inmediatos, a nombre del acudiente principal → 201.
2. `[Int]` Dado un concepto en $0, entonces su cobro queda PAID automáticamente.
3. `[Int]` Dada la inscripción, entonces el primer mes se cobra completo.
4. `[Int]` Dado un cambio posterior en el paquete, entonces la inscripción conserva los precios copiados.
5. `[Int]` Dados conceptos elegidos uno por uno (sin paquete), entonces se generan igual.
6. `[Int]` Dado un cambio de acudiente principal (HU-02.04), entonces los cobros pendientes conservan su responsable y una inscripción nueva usa el principal nuevo.
7. `[Int]` Dado un jugador INACTIVE o GRADUATED, entonces no se puede inscribir (HU-02.12).
8. `[Int]` Dado un jugador o un acudiente con inscripciones o cobros, entonces no se puede borrar: 409 `PLAYER_IN_USE` o `GUARDIAN_IN_USE` (HU-02.11).

**Contrato**
- `POST /api/v1/tenants/{tenantId}/enrollments` → 201
- Petición: `{ playerId, packageId? , items?: [{ conceptId, price? }], billingDay, startDate }`
- Respuesta: `{ id, status, recurringItems: [...], charges: [{ id, description, amount, dueDate, status }] }`
- Errores: 400 `VALIDATION_ERROR` · 404 · 409 `PLAYER_ALREADY_ENROLLED`

**Notas técnicas:** tablas `enrollments`, `enrollment_items`, `charges`. Con EP-09: 422 `PLAN_LIMIT_REACHED`.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `PLAYER_ALREADY_ENROLLED`.
