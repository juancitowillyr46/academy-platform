# HU-05.09 Pantallas de cobros, movimientos y estado de cuenta
MVP · M · Depende de: HU-05.02, HU-05.03, HU-04.10

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-05-09-charges-screens

**Descripción:** como owner, admin o staff, quiero ver en el celular quién debe y qué se ha pagado, para saber a quién cobrar.

**Criterios de aceptación**
1. `[M]` Dada la pestaña «Cobros», entonces arriba muestra lo vencido de la academia con cuántos acudientes y lo recibido hoy con cuántos pagos; «Vencidos» lista a los acudientes del que más debe al que menos, con sus jugadores, qué deben, el valor y los días del vencimiento más viejo (boceto 14). Tocar uno abre su ficha.
2. `[M]` Dado «Pagos de hoy», entonces lista los pagos del día del más reciente al más antiguo, con acudiente, hora, medio y valor, y los revertidos marcados (boceto 14b). El detalle de cada pago llega con HU-05.10.
3. `[M]` Dada la ficha de un jugador, entonces la sección «Inscripción» muestra lo pendiente por pagar, cuántos cobros y cuántos vencidos, y «Ver movimientos» (boceto 5); también para un jugador inactivo o sin inscripción que deba algo. «Registrar pago» llega con HU-05.10.
4. `[M]` Dados los movimientos del jugador, entonces «Cobros» muestra los pendientes o todos, con vencimiento, valor, lo que falta en un abono («Faltan $ 40.000 · Venció el 15/10/2026») y el estado (por vencer, vencida, pagada con su fecha); «Todos» va del vencimiento más nuevo al más viejo y no incluye los anulados; «Pagos» muestra fecha, medio, quién pagó, valor y los revertidos marcados (bocetos 6 y 6b).
5. `[M]` Dada la ficha del acudiente, entonces «Lo que debe» muestra el total y lo vencido, y debajo hay dos pestañas, una lista a la vez: «Pendientes (n)», que abre primero, con los cobros pendientes por jugador (boceto 10), y «Últimos pagos» (boceto 10c). «Registrar pago» llega con HU-05.10.
6. `[M]` Dado un VIEWER, entonces no ve la pestaña «Cobros» ni la información de cobros de las fichas.
7. `[M]` Las pantallas siguen 6.5: carga hasta tener los datos, estado vacío cuando no hay cobros o pagos, y los errores de la API con su mensaje en español.
8. `[Unit]` Dado un acudiente con cobros vencidos, entonces el texto dice cada jugador con lo que debe («Martín, 2 mensualidades», «Tomás, mensualidad y uniforme») y los días desde el vencimiento más viejo («35 días», «1 día»); en el resumen de «Cobros», un valor desde un millón se abrevia («$ 2,8 M») y uno menor va completo.
9. `[Int]` Dado el resumen de la academia, entonces trae `today`, la fecha de hoy en la zona horaria de la academia; «Pagos de hoy» y los días de vencido usan esa fecha, no la del celular.
10. `[Int]` Dada la lista de cobros con `newestFirst=true`, entonces viene del vencimiento más nuevo al más viejo, también entre páginas; sin él, del más viejo al más nuevo, como hoy.
11. `[Int]` Dado un cobro de la lista, entonces trae `responsibleGuardianId`, el acudiente que responde por ese cobro, aunque después cambie el acudiente principal.

**Contrato**
- Usa HU-05.02 y HU-05.03, con tres agregados:
- `GET /api/v1/tenants/{tenantId}/charges/summary` → 200 `{ overdue, overdueGuardians, today }`
- `GET /api/v1/tenants/{tenantId}/charges?...&newestFirst=` → cada elemento agrega `responsibleGuardianId`
- Permisos y errores no cambian.

**Notas técnicas:** bocetos 5, 6, 6b, 10, 14 y 14b, aprobados el 2026-12-16; las pestañas de la ficha del acudiente (10 y 10c), el 2026-12-18. Sin recordatorio masivo por WhatsApp ni atajo para pagar desde la lista. La pestaña «Cobros» es nueva, entre «Buscar» y «Academia». Los agregados a la API y la entrega en dos PR los aprobó el Product Owner el 2026-12-18: aquí no se muestra «Registrar pago» ni se abren los pagos, porque sus pantallas son de HU-05.10. Sin migración.
**Impacto en arquitectura:** —
**Impacto en documentación:** —
