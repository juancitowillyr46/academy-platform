# HU-02.04 Cambiar el acudiente principal
MVP · S · Depende de: HU-02.03

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/players, openspec/specs/audit-soft-delete

**Descripción:** como owner o admin, quiero cambiar quién es el acudiente principal, para que los nuevos cobros salgan a su nombre.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente secundario, cuando lo marco como principal, entonces el anterior pasa a secundario en la misma operación y siempre hay un solo principal → 200.
2. `[Int]` Dado `relationship` o `receivesNotifications`, entonces se guardan; lo que no se envía no cambia.
3. `[Int]` Dado el que ya es principal, cuando lo marco otra vez, entonces responde 200 y nada cambia, tampoco el historial.
4. `[Int]` Dado un STAFF o VIEWER, entonces responde 403 `INSUFFICIENT_ROLE` y la base también lo impide. OWNER y ADMIN pueden.
5. `[Int]` Dado un miembro, un jugador o un acudiente de otra academia, entonces responde 404 y nada cambia.
6. `[Int]` Dado un jugador que no existe, o un acudiente que no está vinculado a él, entonces responde 404 `RESOURCE_NOT_FOUND`.
7. `[Unit]` `[Int]` Dado `isPrimary` en `false`, un dato inválido o una petición sin ningún dato, entonces responde 400 `VALIDATION_ERROR` con el campo. Un valor fuera de la lista de parentescos también responde 400 `VALIDATION_ERROR`, sin el campo.
8. `[Unit]` `[Int]` Dado un cambio de parentesco a `SELF` o desde `SELF`, entonces responde 400 `VALIDATION_ERROR` y nada cambia.
9. `[Int]` Dado un acudiente que se sabe menor de 18 años, cuando lo marco como principal, entonces responde 400 `VALIDATION_ERROR` y nada cambia.
10. `[Int]` Dados dos cambios de principal a la vez, entonces ambos responden 200, queda un solo principal y gana el último.
11. `[Int]` Dado un fallo al guardar, entonces no queda ningún dato a medias.
12. `[Int]` Dado un cambio, entonces `audit_logs` guarda el autor, la fecha, los ids del jugador y del acudiente, y el antes y el después, sin datos personales.

**Contrato**
- `PATCH /api/v1/tenants/{tenantId}/players/{playerId}/guardians/{guardianId}` (OWNER, ADMIN) → 200
- Petición: `{ isPrimary, relationship, receivesNotifications }`. Todos opcionales, al menos uno. `isPrimary` solo puede ser `true`.
- Respuesta: `{ playerId, guardianId, relationship, isPrimary, receivesNotifications }`
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND`

**Notas técnicas:** todo en una transacción. Los cobros se prueban en HU-04.03, HU-04.04 y HU-04.05.
**Impacto en arquitectura:** —
**Impacto en documentación:** [5.4](../../data-model.md), `guardian_links`: OWNER y ADMIN modifican. Historia nueva: HU-00.11.
