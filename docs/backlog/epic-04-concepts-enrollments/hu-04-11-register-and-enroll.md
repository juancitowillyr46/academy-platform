# HU-04.11 Registrar e inscribir en una sola operación
MVP · M · Depende de: HU-04.03, HU-04.10, HU-02.23, HU-02.17

Épica: [EP-04](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-04-11-register-and-enroll

**Descripción:** como owner, admin o staff, quiero que al inscribir un jugador queden sus datos y su inscripción de una vez, para que ningún jugador quede a medias.

**Criterios de aceptación**
1. `[Int]` Dado un registro con su inscripción (paquete o conceptos, día de cobro y fecha de inicio), entonces jugador, acudiente, inscripción y cobros se guardan en una sola transacción → 201.
2. `[Int]` Dado un registro sin inscripción en la petición, entonces el jugador queda inscrito sin cobros, con inicio en su fecha de ingreso y día de cobro 5.
3. `[Int]` Dado un error en la inscripción (paquete no disponible, concepto o fecha inválidos), entonces no queda ni el jugador.
4. `[Int]` Dados los jugadores ACTIVE sin inscripción que ya existen, cuando se aplica la migración, entonces cada uno queda inscrito sin cobros, con inicio en su fecha de ingreso y día de cobro 5. Los INACTIVE, GRADUATED y borrados no cambian.
5. `[Unit]` `[M]` Dado «Inscribir», entonces hay un paso 3 «Paquete y cobros» con un paquete, conceptos sueltos o «Definir los cobros después», y su resumen (bocetos 13 y 13c).
6. `[M]` Dado un error en el paso 3, entonces se ve en su paso sin perder lo escrito. La autorización se guarda después, como hoy (HU-02.17).

**Contrato**
- `POST /api/v1/tenants/{tenantId}/players` agrega el opcional `enrollment: { packageId?, items?: [{ conceptId }], billingDay, startDate }`. La respuesta agrega `enrollmentId`.
- Errores: los de HU-02.23 y HU-04.03 (los de la inscripción, con el campo bajo `enrollment.`).

**Notas técnicas:** bocetos 13 y 13c, aprobados el 2026-12-12; el paso pasa a «3 de 3». La migración escribe `enrollments` sin autor ni fila en `audit_logs`, con ids `gen_random_uuid()` (excepción a UUID v7). Toca datos de menores y dinero: historia delicada.
**Impacto en arquitectura:** el registro (People) inscribe por `Billing.Contracts` en su misma transacción.
**Impacto en documentación:** [5.5](../../data-model.md) (todo jugador que se registra queda inscrito).
