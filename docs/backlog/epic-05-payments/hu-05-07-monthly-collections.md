# HU-05.07 Recaudo del mes
MVP · M · Depende de: HU-05.01, HU-05.02

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/payments, openspec/specs/players, openspec/specs/mobile-players

**Descripción:** como owner o admin, quiero ver en el inicio cuánto ha recibido la academia en el mes, cuánto de lo que vence está pagado y cómo va frente a los meses anteriores, para saber si la academia va bien sin hacer cuentas.

**Criterios de aceptación**
1. `[Int]` Dado el mes en curso, entonces `received` suma todos los pagos con fecha de pago en el mes, también los de deudas viejas; los revertidos no suman, ni en este mes ni en los anteriores.
2. `[Int]` Dados los cobros que vencen en el mes, entonces `due` suma su valor y `paid` lo que ya se les abonó, sin importar cuándo se pagó; los anulados no cuentan y un pago de una deuda vieja no cambia `paid`.
3. `[Int]` Dados los cobros vencidos antes del primer día del mes, entonces `overdueBefore` suma su saldo, aparte de `due`.
4. `[Int]` Dado el recaudo de los últimos 6 meses, entonces vienen 6 meses del más viejo al actual; un mes sin pagos viene en 0.
5. `[Int]` El mes es el de hoy en la zona horaria de la academia, para el dinero y para los jugadores nuevos.
6. `[Int]` Dados los jugadores activos, entonces devuelve cuántos son, cuántos ingresaron este mes, cuántos tienen al menos un cobro vencido y cuántos están al día (los demás, también los que no tienen cobros). Los inactivos y retirados no cuentan.
7. `[Int]` Dado un STAFF o VIEWER, entonces el recaudo responde 403 `INSUFFICIENT_ROLE`; el resumen de jugadores responde a todos los roles, pero a VIEWER le llegan vacíos «al día» y «vencidos», nunca en 0. Dada otra academia, los dos responden 404.
8. `[Unit]` Dado lo pagado y lo que vence, entonces el porcentaje se redondea hacia abajo (100 % solo si todo está pagado) y no existe si nada vence en el mes.
9. `[M]` Dado un owner o admin, entonces el inicio se ve como el boceto 3; «Vencido de meses anteriores» y «con pagos vencidos» abren Cobros, y «activos» abre Buscar. Si nada vence en el mes no salen la barra ni el porcentaje; si no hay deuda anterior, esa fila no sale.
10. `[M]` Dado un STAFF, entonces ve solo los cuatro datos de jugadores (boceto 3b); dado un VIEWER, solo activos y nuevos (boceto 3c).
11. `[M]` El inicio se actualiza al registrar o revertir un pago y al volver a la pestaña; muestra carga hasta tener los datos y los errores con su mensaje en español. Sin jugadores activos, sigue el estado vacío de hoy (boceto 24b).

**Contrato**
- `GET /api/v1/tenants/{tenantId}/payments/monthly-summary` (OWNER, ADMIN) → 200 `{ month, received, due, paid, overdueBefore, months: [{ month, received }] }`; `month` como `"2026-12"`; `months` trae 6 elementos y el último es el mes en curso.
- `GET /api/v1/tenants/{tenantId}/players/summary` (todos los roles) → 200 `{ active, joinedThisMonth, upToDate, overdue }`; `upToDate` y `overdue` son `null` para VIEWER.
- Errores: 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`

**Notas técnicas:** evaluación técnica y bocetos 3, 3b y 3c aprobados por el Product Owner el 2026-12-18. Sin migración. Que STAFF no vea el recaudo del mes simplifica su inicio: sus pagos y lo vencido los sigue viendo en Cobros. Mientras no exista HU-04.05, las mensualidades no se generan solas y `due` solo trae el primer mes de cada inscripción: el porcentaje será fiable desde esa historia. Fuera de alcance: recaudo por concepto y medio de pago, jugadores por año de nacimiento y género, y registrar un pago desde el inicio.
**Impacto en arquitectura:** —
**Impacto en documentación:** [arquitectura](../../architecture.md) (fila «Inicio» de la tabla de pantallas y lista de pantallas construidas) y [convenciones](../../conventions.md) (el recaudo del inicio ya existe).
