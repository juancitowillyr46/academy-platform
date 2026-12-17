# HU-05.02 Consultar cobros y pagos
MVP · M · Depende de: HU-05.01

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-05-02-list-pending-charges

**Descripción:** como owner, admin o staff, quiero ver qué se debe y qué se pagó, por jugador, por acudiente o de toda la academia, para saber a quién cobrar.

**Criterios de aceptación**
1. `[Int]` Dado un filtro por jugador o por acudiente responsable, entonces devuelve sus cobros con monto, abonado, saldo y la fecha en que se terminaron de pagar; los PAID y VOID solo si se piden por estado.
2. `[Int]` Dado un cobro con vencimiento pasado y saldo, entonces aparece con `isOverdue = true`; el vencimiento se compara con la fecha de hoy en la zona horaria de la academia.
3. `[Int]` Dada la ficha de un jugador, entonces `balance` da lo pendiente, lo vencido y cuántos cobros hay de cada uno (boceto 5), en vez de 0 (HU-02.08), y llega vacío para VIEWER; el resumen de la academia da lo vencido y cuántos acudientes lo deben (boceto 14).
4. `[Int]` Dada la lista de vencidos por acudiente, entonces viene ordenada del que más debe al que menos, con sus jugadores, la categoría de cada cobro vencido y el vencimiento más viejo (boceto 14).
5. `[Int]` Dado un día, entonces la lista de pagos de ese día viene del más reciente al más antiguo, y el resumen da el total recibido y cuántos pagos (boceto 14b); los revertidos aparecen marcados y no suman.
6. `[Int]` Dado un jugador, entonces la lista de pagos muestra los que tocaron sus cobros, con lo aplicado a ese jugador (boceto 6b).
7. `[Int]` Dado un VIEWER, entonces responde 403 `INSUFFICIENT_ROLE`; dado un jugador o acudiente de otra academia, 404.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/charges?playerId=&guardianId=&status=&overdue=&page=&pageSize=` → 200, lista paginada `{ id, playerId, playerName, description, category, period, amount, paid, balance, dueDate, paidOn, status, isOverdue }`
- `GET /api/v1/tenants/{tenantId}/charges/summary` → 200 `{ overdue, overdueGuardians }`
- `GET /api/v1/tenants/{tenantId}/players/{playerId}`: `balance` pasa a `{ pending, pendingCount, overdue, overdueCount }` con datos reales.
- `GET /api/v1/tenants/{tenantId}/charges/overdue-by-guardian?page=&pageSize=` → 200, lista paginada `{ guardianId, fullName, overdue, oldestDueDate, players: [{ playerId, firstName, categories }] }`
- `GET /api/v1/tenants/{tenantId}/payments?paidOn=&playerId=&guardianId=&page=&pageSize=` → 200, lista paginada `{ id, receiptNumber, payerName, amount, method, paidOn, registeredAt, status, concepts }`; con `playerId`, `amount` es lo aplicado a ese jugador.
- `GET /api/v1/tenants/{tenantId}/payments/summary?paidOn=` → 200 `{ total, count }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`

**Notas técnicas:** vista `v_charge_balances` (`security_invoker`): abonado y saldo solo con pagos CONFIRMED. El celular arma el texto «Martín, 2 mensualidades» con las categorías. Sumas y conteos en la base, nunca en memoria. Índices para filtrar cobros por jugador, por responsable y por vencimiento, y pagos por fecha.
**Impacto en arquitectura:** —
**Impacto en documentación:** [5.7](../../data-model.md#57-vistas) (columnas de `v_charge_balances`; lo vencido se calcula en la consulta), HU-02.08 (nota de `balance`).
