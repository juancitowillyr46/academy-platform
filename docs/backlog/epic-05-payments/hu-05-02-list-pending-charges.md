# HU-05.02 Consultar cobros pendientes
MVP · S · Depende de: HU-05.01

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

**Descripción:** como miembro, quiero ver los cobros pendientes de un jugador o un acudiente, para saber qué cobrar.

**Criterios de aceptación**
1. `[Int]` Dado un filtro por jugador o por acudiente responsable, entonces devuelve sus cobros con monto, abonado y saldo.
2. `[Int]` Dado un cobro con vencimiento pasado y saldo, entonces aparece con `isOverdue = true`.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/charges?playerId=&guardianId=&status=&overdue=&page=` → 200, lista paginada `{ id, description, period, amount, paid, balance, dueDate, status, isOverdue }`
- Errores: 400 `VALIDATION_ERROR`

**Notas técnicas:** vista `v_charge_balances`; vencido calculado con la fecha de la academia.
**Impacto en arquitectura:** —
**Impacto en documentación:** —
