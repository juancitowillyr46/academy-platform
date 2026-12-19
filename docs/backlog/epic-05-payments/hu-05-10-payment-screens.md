# HU-05.10 Pantallas de registrar pago, recibo y reversa
MVP · M · Depende de: HU-05.01, HU-05.04, HU-05.08, HU-05.09

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-05-10-payment-screens

**Descripción:** como owner, admin o staff, quiero registrar un pago desde el celular y compartir el recibo, y como owner o admin revertirlo, para llevar la caja al día.

**Criterios de aceptación**
1. `[M]` Dado «Registrar pago», que esta historia agrega en la ficha del jugador y del acudiente cuando hay algo pendiente (bocetos 5 y 10), entonces paga el acudiente responsable y «Cambiar» deja elegir otro acudiente vinculado a todos los jugadores que deben; la pantalla muestra lo que debe y no deja recibir más (boceto 15).
2. `[Unit]` `[M]` Dado un valor, entonces la app lo reparte de la deuda más vieja a la más nueva entre los cobros pendientes, también de hermanos, y muestra en cada uno si queda pagado, con abono o sigue pendiente.
3. `[Unit]` `[M]` Dado «Repartir de otra forma», entonces escribo el valor de cada cobro; «Usar este reparto» solo se habilita cuando suma lo que paga y ningún cobro recibe más de lo que debe (boceto 15b).
4. `[M]` Dados medio de pago (5 opciones), referencia opcional y fecha (hoy por defecto, no futura), cuando registro, entonces se envía una sola vez aunque toque dos veces o se corte la red (la misma `Idempotency-Key` en los reintentos) y abre el recibo (boceto 15c).
5. `[M]` Dado el recibo, entonces «Compartir recibo» descarga el PDF y abre el menú del sistema para enviarlo por WhatsApp u otra app; «Listo» vuelve a la ficha.
6. `[M]` Dado el detalle de un pago, que se abre al tocarlo en «Pagos de hoy», en los movimientos del jugador o en la ficha del acudiente, entonces muestra estado, recibo, fecha, medio, quién lo registró y a qué se aplicó, y «Ver y compartir recibo»; «Revertir pago» solo para owner y admin (boceto 15d).
7. `[M]` Dado «Revertir pago», entonces confirma con el valor del pago que se vuelve a deber, el recibo que queda anulado y el motivo obligatorio (boceto 15e); después, el recibo se ve anulado (boceto 15f).
8. `[M]` Dada una academia sin datos legales, entonces el pago se registra y, en vez del recibo, la pantalla muestra «Pago registrado» con el aviso «Para compartir recibos, el administrador(a) principal debe completar los datos legales»; al owner le muestra el enlace a «Datos legales». Lo mismo en «Ver y compartir recibo» del detalle.
9. `[M]` Las pantallas siguen 6.5: formulario sin barra inferior, un botón principal deshabilitado hasta completar y los errores de la API con su mensaje en español.

**Contrato**
- Usa HU-05.01, HU-05.04 y HU-05.08 (el recibo en pantalla lee `GET /receipt-issuer`).

**Notas técnicas:** bocetos 15, 15b, 15c, 15d, 15e y 15f, aprobados el 2026-12-16. El reparto propuesto es una regla de `packages/domain`; la API es la que manda. El responsable sale de `responsibleGuardianId` de cada cobro (HU-05.09), no del acudiente principal. El PDF se descarga con `expo-file-system` y se comparte con `expo-sharing`: falta probarlo en Expo Go, es lo primero de la historia. Sin foto del comprobante.
**Impacto en arquitectura:** primeras dependencias `expo-file-system` y `expo-sharing` en el móvil.
**Impacto en documentación:** —
