# HU-04.03 Inscribir jugador con paquete o conceptos sueltos
MVP · M · Depende de: HU-04.02, EP-02

Épica: [EP-04](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-04-03-enroll-player

**Descripción:** como owner, admin o staff, quiero inscribir a un jugador, para que se le generen sus cobros.

**Criterios de aceptación**
1. `[Unit]` `[Int]` Dado un paquete, cuando inscribo, entonces cada concepto mensual queda como ítem recurrente (precio, precio regular y último periodo de promoción) con su cobro del primer mes, y cada concepto único queda como cobro; todos PENDING a nombre del acudiente principal → 201.
2. `[Int]` Dado un concepto en $0, entonces su cobro queda PAID.
3. `[Unit]` `[Int]` Dada una fecha de inicio, entonces el primer periodo es el mes de esa fecha, se cobra completo y vence en la fecha de inicio o, si ya pasó, hoy.
4. `[Int]` Dado un cambio posterior en el paquete o en el precio de un concepto, entonces la inscripción y sus cobros conservan los precios copiados.
5. `[Int]` Dados conceptos elegidos uno por uno (sin paquete), entonces se generan igual, al precio de lista.
6. `[Int]` Dado ni paquete ni conceptos, entonces queda inscrito sin cobros → 201; después se le asignan una sola vez, con la fecha de inicio y el día de cobro que se envíen. Si ya tiene cobros → 409 `ENROLLMENT_HAS_CHARGES`.
7. `[Int]` Dado un jugador INACTIVE o GRADUATED, entonces no se puede inscribir ni asignar cobros: 409 `PLAYER_NOT_ACTIVE` (HU-02.12).
8. `[Int]` Dado un jugador ya inscrito (también con dos solicitudes a la vez), entonces responde 409 `PLAYER_ALREADY_ENROLLED` y hay una sola inscripción.
9. `[Int]` Dado un paquete que no está disponible hoy (inactivo, fuera de vigencia o con un concepto inactivo), entonces 409 `PACKAGE_NOT_AVAILABLE`; dado un concepto inactivo o que no existe, 400 `VALIDATION_ERROR` con el campo.
10. `[Int]` Dado un cambio de acudiente principal (HU-02.04), entonces los cobros pendientes conservan su responsable.
11. `[Int]` Dado un jugador con cobros no anulados, o un acudiente que es responsable de alguno, entonces no se puede borrar: 409 `PLAYER_IN_USE` o `GUARDIAN_IN_USE`. Sin cobros no anulados, el jugador se borra y su inscripción queda ENDED (HU-02.11).
12. `[Int]` Dado un concepto con ítems recurrentes vigentes o con cobros no anulados, entonces no se puede borrar ni cambiar su periodicidad: 409 `CONCEPT_IN_USE` (HU-04.01).
13. `[Int]` Dado un jugador inscrito, cuando consulto su inscripción, entonces trae fecha de inicio, día de cobro, paquete, ítems recurrentes y cobros no anulados. VIEWER → 403 `INSUFFICIENT_ROLE`; sin inscripción → 404.
14. `[Int]` Dado un miembro de otra academia, o un jugador, paquete, concepto o inscripción de otra academia, entonces responde 404 y nada cambia; la base también lo impide.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/enrollments` (OWNER, ADMIN, STAFF) → 201
  - Petición: `{ playerId, packageId?, items?: [{ conceptId }], billingDay, startDate }` (`packageId` o `items`, no ambos)
- `POST /api/v1/tenants/{tenantId}/enrollments/{enrollmentId}/charges` (OWNER, ADMIN, STAFF) → 200: asigna cobros a una inscripción sin ellos
  - Petición: `{ packageId?, items?: [{ conceptId }], billingDay, startDate }` (uno de los dos)
- `GET /api/v1/tenants/{tenantId}/players/{playerId}/enrollment` (OWNER, ADMIN, STAFF) → 200
- Respuesta de las tres: `{ id, playerId, status, startDate, billingDay, packageId, packageName, recurringItems: [{ id, conceptId, name, price, regularPrice, promoUntilPeriod }], charges: [{ id, description, amount, dueDate, status }] }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND` · 409 `PLAYER_ALREADY_ENROLLED` · 409 `PLAYER_NOT_ACTIVE` · 409 `PACKAGE_NOT_AVAILABLE` · 409 `ENROLLMENT_HAS_CHARGES`

**Notas técnicas:** tablas `enrollments`, `enrollment_items`, `charges` (con `enrollment_id` en `charges` para saber qué cobros creó la inscripción, y `voided_at` en `enrollment_items`). `billingDay` de 1 a 28. `startDate` desde el día 1 del mes en curso hasta 60 días después de hoy, en la zona de la academia. La cantidad de un ítem del paquete multiplica el precio. Sin descuentos fuera de un paquete. Toca dinero y permisos: historia delicada. Con EP-09: 422 `PLAN_LIMIT_REACHED`.
**Impacto en arquitectura:** primeros contratos entre People y Billing (`People.Contracts` y `Billing.Contracts`).
**Impacto en documentación:** [5.4](../../data-model.md) (`enrollments`, `enrollment_items`, `charges`), catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `PLAYER_ALREADY_ENROLLED`, `PLAYER_NOT_ACTIVE`, `PLAYER_IN_USE`, `PACKAGE_NOT_AVAILABLE`, `ENROLLMENT_HAS_CHARGES`; nota de HU-02.11 y HU-04.01.
