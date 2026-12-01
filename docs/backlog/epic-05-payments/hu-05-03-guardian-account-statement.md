# HU-05.03 Estado de cuenta del acudiente
MVP · M · Depende de: HU-05.02

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

**Descripción:** como admin o staff, quiero ver el estado de cuenta de un acudiente, para saber cuánto debe y de qué, y compartirlo.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente con dos jugadores, entonces el estado de cuenta incluye los cobros de ambos con monto, abonado y saldo.
2. `[Int]` Entonces incluye total adeudado y total vencido, y los últimos pagos.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/guardians/{guardianId}/account-statement` → 200
- Respuesta: `{ guardian: { id, fullName }, totals: { pending, overdue }, players: [{ playerId, fullName, charges: [...] }], recentPayments: [...] }`
- Errores: 404

**Notas técnicas:** define la vista `v_account_statements` (pendiente en [5.7](../../data-model.md#57-vistas)).
**Impacto en arquitectura:** —
**Impacto en documentación:** [5.7](../../data-model.md#57-vistas) (definición de `v_account_statements`).
