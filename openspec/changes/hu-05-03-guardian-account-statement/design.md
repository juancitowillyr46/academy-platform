# Design: HU-05.03

## Contrato

`GET /api/v1/tenants/{tenantId}/guardians/{guardianId}/account-statement` (OWNER, ADMIN, STAFF) → 200
```json
{ "guardian": { "id": "…", "fullName": "Laura Ríos" }, "totals": { "pending": 280000, "overdue": 120000 },
  "players": [{ "playerId": "…", "fullName": "Tomás Ríos",
    "charges": [{ "id": "…", "description": "Uniforme completo", "amount": 120000, "paid": 80000, "balance": 40000, "dueDate": "2026-10-15", "isOverdue": true }] }],
  "recentPayments": [{ "id": "…", "paidOn": "2026-11-28", "method": "CASH", "concepts": ["Mensualidad octubre"], "amount": 80000, "status": "CONFIRMED" }] }
```
Errores: 401 · 403 `INSUFFICIENT_ROLE` / `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND`.

## Decisions

- **Consulta, no vista:** tres consultas sobre `v_charge_balances` (HU-05.02) y `payments`: totales agregados en SQL, cobros pendientes ordenados por jugador y vencimiento, y los 5 pagos más recientes con sus conceptos. Una vista no puede recibir la fecha de la academia ni el límite de 5; por eso sale `v_account_statements` de 5.7.
- **Cobros por responsable, pagos por pagador:** la deuda es de `responsible_guardian_id`; los pagos, los que hizo como `payer_guardian_id`. Se incluyen pagos revertidos, marcados.
- **Nombres:** acudiente y jugadores por lote con `People.Contracts`; el acudiente inexistente o borrado da 404 antes de consultar Billing.
- **Sin paginar:** el estado de cuenta de un acudiente es acotado (sus cobros pendientes y 5 pagos); no es una lista de la regla de paginación.

## Ajustes al implementar

- **Totales en memoria:** la respuesta ya trae todos los cobros pendientes, así que los totales se suman de esos mismos cobros y no con otra consulta: siempre cuadran con la lista.
- **Cobros sin jugador:** `charges.player_id` admite vacío; esos cobros van en un grupo con `playerId` y `fullName` vacíos, para que la lista sume lo mismo que los totales.
- **Orden:** jugadores por nombre, cobros por vencimiento y pagos por el momento de su registro, como en `GET /payments`.
