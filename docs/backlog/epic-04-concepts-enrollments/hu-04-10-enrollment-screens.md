# HU-04.10 Pantallas de la inscripción en la ficha y filtro «Sin cobros»
MVP · M · Depende de: HU-04.03, HU-04.09, HU-02.15

Épica: [EP-04](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-04-10-enrollment-screens

**Descripción:** como owner, admin o staff, quiero ver y asignar los cobros desde la ficha del jugador, para corregir una inscripción desde el celular.

**Criterios de aceptación**
1. `[M]` Dada la ficha de un jugador inscrito, entonces la sección «Inscripción» muestra paquete, fecha de inicio y día de cobro; sin cobros, «Sin asignar» y «Asignar cobros» (bocetos 5 y 5c). No muestra saldo ni «Registrar pago» (EP-05).
2. `[M]` Dado un jugador activo sin inscripción, entonces la sección dice «Sin asignar» y «Asignar cobros» lo inscribe.
3. `[Unit]` `[M]` Dado «Asignar cobros», entonces elijo un paquete o conceptos sueltos, fecha de inicio y día de cobro, y veo lo que se cobra al inicio, el total y lo que sigue cada mes (boceto 5d).
4. `[M]` Dado «Quitar cobros» (OWNER y ADMIN), entonces veo los cobros que se anulan y el motivo es obligatorio (boceto 5e).
5. `[M]` Dado un VIEWER, entonces la ficha no muestra la sección «Inscripción».
6. `[Int]` `[M]` Dado el filtro «Sin cobros» en Buscar, entonces lista los jugadores activos sin ítems recurrentes vigentes ni cobros no anulados, tengan o no inscripción (boceto 4). VIEWER no ve el filtro y la API le responde 403 `INSUFFICIENT_ROLE`.
7. `[M]` Las pantallas siguen 6.5: formulario sin barra inferior, un botón principal deshabilitado hasta completar y los errores de la API con su mensaje en español.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/players` agrega el filtro opcional `withoutCharges=true` (OWNER, ADMIN, STAFF).
- El resto usa HU-04.03 y HU-04.09.

**Notas técnicas:** bocetos 4, 5, 5c, 5d y 5e, aprobados el 2026-12-12. El resumen «Se cobra hoy» lo calcula el celular con las reglas de HU-04.03; la API es la que manda. El paso 3 de inscribir es de HU-04.11.
**Impacto en arquitectura:** —
**Impacto en documentación:** —
