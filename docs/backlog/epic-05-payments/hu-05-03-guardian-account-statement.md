# HU-05.03 Estado de cuenta del acudiente
MVP · M · Depende de: HU-05.02

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-05-03-guardian-account-statement

**Descripción:** como owner, admin o staff, quiero ver en la ficha del acudiente cuánto debe y de qué, para cobrarle o registrar su pago.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente responsable de cobros de dos jugadores, entonces el estado de cuenta incluye los cobros pendientes de ambos, agrupados por jugador, con monto, abonado, saldo y vencimiento.
2. `[Int]` Entonces incluye el total adeudado, el total vencido y los últimos 5 pagos que hizo, con fecha, medio, conceptos y valor (boceto 10).
3. `[Int]` Dado un acudiente sin cobros pendientes, entonces los totales son 0 y la lista de cobros está vacía → 200.
4. `[Int]` Dado un VIEWER, entonces responde 403 `INSUFFICIENT_ROLE`; dado un acudiente de otra academia o borrado, 404.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/guardians/{guardianId}/account-statement` → 200
- Respuesta: `{ guardian: { id, fullName }, totals: { pending, overdue }, players: [{ playerId, fullName, charges: [{ id, description, amount, paid, balance, dueDate, isOverdue }] }], recentPayments: [{ id, paidOn, method, concepts, amount, status }] }`
- Errores: 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`

**Notas técnicas:** es una consulta sobre `v_charge_balances` y `payments`, no una vista: `v_account_statements` sale de 5.7. Los cobros son los que tienen al acudiente como responsable; los pagos, los que hizo como pagador.
**Impacto en arquitectura:** —
**Impacto en documentación:** [5.7](../../data-model.md#57-vistas) (se quita `v_account_statements`), [open-questions.md](../../open-questions.md) (se cierra «Estado de cuenta»).
