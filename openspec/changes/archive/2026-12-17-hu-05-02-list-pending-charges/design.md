# Design: HU-05.02

## Context

Hay pagos y abonos desde HU-05.01. `GetPlayer` (People) devuelve `balance: { pending, overdue }` siempre en 0. `IAcademyClock.TodayAsync` da la fecha de la academia.

## Contrato

Todas: OWNER, ADMIN, STAFF; VIEWER → 403 `INSUFFICIENT_ROLE`. Listas paginadas (`items`, `page`, `pageSize`, `totalCount`, `totalPages`; `pageSize` ≤ 100).

- `GET /charges?playerId=&guardianId=&status=&overdue=&page=&pageSize=` → `{ id, playerId, playerName, description, category, period, amount, paid, balance, dueDate, paidOn, status, isOverdue }`. `playerId` y `guardianId` no van juntos (400). Sin `status`: PENDING y PARTIAL. Orden: vencimiento, luego descripción.
- `GET /charges/summary` → `{ overdue, overdueGuardians }`.
- `GET /charges/overdue-by-guardian?page=&pageSize=` → `{ guardianId, fullName, overdue, oldestDueDate, players: [{ playerId, firstName, categories }] }`. Orden: `overdue` de mayor a menor, luego `guardianId`.
- `GET /payments?paidOn=&playerId=&guardianId=&page=&pageSize=` → `{ id, receiptCode, payerName, amount, method, paidOn, registeredAt, status, concepts }`; a lo más un filtro de persona; orden `registeredAt` de más reciente a más antiguo.
- `GET /payments/summary?paidOn=` (obligatorio) → `{ total, count }`, solo CONFIRMED.
- `GET /players/{playerId}` → `balance: { pending, pendingCount, overdue, overdueCount }`, `null` para VIEWER.
- Errores: 400 `VALIDATION_ERROR` · 401 · 403 `INSUFFICIENT_ROLE` / `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` (jugador o acudiente del filtro que no es de la academia).

## Decisions

- **`v_charge_balances`** (`security_invoker = true`, en `database/views/`): cobros no anulados y anulados con `paid` = suma de abonos de pagos CONFIRMED, `balance = amount - paid`, `paid_on` = el `paid_on` más reciente si está PAID, y `category` del concepto. Mapeada como entidad sin clave con `ITenantEntity`. **`is_overdue` no va en la vista:** depende de la fecha de la academia, que la consulta recibe de `IAcademyClock`; así la vista no lee `tenants` ni la hora del servidor. Se corrige 5.7.
- **Sumas y agrupaciones en la base:** `GroupBy` de EF traducido a SQL para el resumen y los vencidos por acudiente; la página se arma en SQL y después se piden los nombres de esa página por lote a `People.Contracts` (una consulta). Nunca se cargan todos los cobros en memoria.
- **Vencidos por acudiente:** agrupa por `responsible_guardian_id`; los jugadores y categorías de la página salen de una segunda consulta con los ids de esa página.
- **Lo aplicado a un jugador:** con `playerId`, `amount` es la suma de los abonos del pago a cobros de ese jugador.
- **Saldo de la ficha:** `IPlayerCharges.BalanceAsync(playerId, today)` (Billing) lo calcula; `GetPlayer` lo llama solo si el rol no es VIEWER. Se elige frente a un `GET /charges/summary?playerId=` para no pedir dos veces lo mismo: la ficha ya trae `balance` (HU-02.08).
- **404 del filtro:** si el jugador o acudiente no existe en la academia, responde 404 en vez de una lista vacía, con `IPlayerDirectory.FindAsync` y una búsqueda equivalente de acudiente en `People.Contracts`.
- **Índices:** `charges (tenant_id, due_date)`; los de jugador y responsable existen (HU-04.03); los de pagos y abonos los crea HU-05.01.

## Risks / Trade-offs

- [El total de vencidos por acudiente recorre todos los cobros con saldo de la academia] → Volumen de una academia; índice por vencimiento.
- [Cambia el tipo de `PlayerBalance` en el contrato] → El móvil no lo usa todavía (HU-02.08 pedía no mostrarlo); se regenera el cliente.

## Ajustes al implementar

- **Nombres:** `IPlayerDirectory.FullNamesAsync` pasa a `NamesAsync`, que da nombre y apellido por separado: los vencidos por acudiente muestran solo el nombre del jugador.
- **404 del acudiente:** usa `PlayersOfGuardianAsync` (HU-05.01); no hizo falta una búsqueda nueva.
- **`guardianId` en los pagos** es quien pagó, como en HU-05.03; en los cobros, el responsable.
- **Página de una lista:** el cálculo de página y tamaño, que cada lista repetía, vive en `PageWindow` (`Shared.Kernel`); lo usan las tres listas nuevas.
- **Vistas:** `CoreSchemaTests` exige `security_invoker` en toda vista de `public`.
