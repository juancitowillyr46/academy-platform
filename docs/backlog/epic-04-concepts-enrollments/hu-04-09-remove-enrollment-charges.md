# HU-04.09 Quitar los cobros de una inscripción
MVP · S · Depende de: HU-04.03

Épica: [EP-04](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-04-09-remove-enrollment-charges

**Descripción:** como owner o admin, quiero quitar los cobros de una inscripción mal hecha, para asignar los correctos.

**Criterios de aceptación**
1. `[Int]` Dada una inscripción con cobros sin pagos y un motivo, cuando los quito, entonces sus cobros quedan VOID con ese motivo y sus ítems recurrentes anulados; nada se borra y el jugador sigue inscrito, sin paquete → 200.
2. `[Int]` Dado un cobro de la inscripción con pagos (PARTIAL, o PAID con monto mayor que 0), entonces 409 `CHARGE_HAS_PAYMENTS` y nada cambia.
3. `[Int]` Dada una inscripción sin cobros, entonces 409 `ENROLLMENT_WITHOUT_CHARGES`.
4. `[Int]` Dados los cobros quitados, entonces se le pueden asignar otros (HU-04.03).
5. `[Unit]` `[Int]` Dado un motivo vacío o de más de 200 caracteres, entonces 400 `VALIDATION_ERROR`.
6. `[Int]` Dado un STAFF o VIEWER, entonces 403 `INSUFFICIENT_ROLE` y la base también lo impide.
7. `[Int]` Dado un miembro o una inscripción de otra academia, entonces 404 y nada cambia.
8. `[Int]` Dado un cambio, entonces `audit_logs` guarda quién, cuándo, el estado antes y después y el motivo.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/enrollments/{enrollmentId}/charges/void` (OWNER, ADMIN) → 200
- Petición: `{ reason }`
- Respuesta: la inscripción (HU-04.03), sin ítems ni cobros
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND` · 409 `CHARGE_HAS_PAYMENTS` · 409 `ENROLLMENT_WITHOUT_CHARGES`

**Notas técnicas:** solo los cobros de la inscripción (`charges.enrollment_id`); los cobros sueltos (HU-04.04) no se tocan. Anular un solo cobro es HU-04.06. Toca dinero y permisos: historia delicada.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `CHARGE_HAS_PAYMENTS`, `ENROLLMENT_WITHOUT_CHARGES`.
