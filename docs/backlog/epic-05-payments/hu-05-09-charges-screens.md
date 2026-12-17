# HU-05.09 Pantallas de cobros, movimientos y estado de cuenta
MVP · M · Depende de: HU-05.02, HU-05.03, HU-04.10

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-05-09-charges-screens

**Descripción:** como owner, admin o staff, quiero ver en el celular quién debe y qué se ha pagado, para saber a quién cobrar.

**Criterios de aceptación**
1. `[M]` Dada la pestaña «Cobros», entonces arriba muestra lo vencido de la academia con cuántos acudientes y lo recibido hoy con cuántos pagos; «Vencidos» lista a los acudientes del que más debe al que menos, con sus jugadores, qué deben, el valor y los días del vencimiento más viejo (boceto 14). Tocar uno abre su ficha.
2. `[M]` Dado «Pagos de hoy», entonces lista los pagos del día del más reciente al más antiguo, con acudiente, hora, medio y valor (boceto 14b). Tocar uno abre su detalle (HU-05.10).
3. `[M]` Dada la ficha de un jugador, entonces la sección «Inscripción» muestra lo pendiente por pagar, cuántos cobros y cuántos vencidos, «Ver movimientos» y «Registrar pago» (boceto 5).
4. `[M]` Dados los movimientos del jugador, entonces «Cobros» muestra los pendientes o todos, con vencimiento, valor, lo que falta en un abono y el estado (por vencer, vencida, pagada con su fecha); «Pagos» muestra fecha, medio, quién pagó, valor y los revertidos marcados (bocetos 6 y 6b).
5. `[M]` Dada la ficha del acudiente, entonces «Lo que debe» muestra el total y lo vencido, «Registrar pago», los cobros pendientes por jugador y los últimos pagos (boceto 10).
6. `[M]` Dado un VIEWER, entonces no ve la pestaña «Cobros» ni la información de cobros de las fichas.
7. `[M]` Las pantallas siguen 6.5: carga hasta tener los datos, estado vacío cuando no hay cobros o pagos, y los errores de la API con su mensaje en español.

**Contrato**
- Usa HU-05.02 y HU-05.03.

**Notas técnicas:** bocetos 5, 6, 6b, 10, 14 y 14b, aprobados el 2026-12-16. Sin recordatorio masivo por WhatsApp ni atajo para pagar desde la lista. La pestaña «Cobros» es nueva, entre «Buscar» y «Academia».
**Impacto en arquitectura:** —
**Impacto en documentación:** —
