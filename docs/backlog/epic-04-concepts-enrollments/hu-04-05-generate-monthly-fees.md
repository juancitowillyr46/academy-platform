# HU-04.05 Generar las mensualidades del periodo
MVP · M · Depende de: HU-04.03

Épica: [EP-04](README.md) · Estado: ver la tabla de la épica

**Descripción:** como academia, quiero que las mensualidades se generen solas, para no crearlas a mano.

**Criterios de aceptación**
1. `[Int]` Dado un ítem recurrente activo, cuando corre el job del periodo, entonces se crea un cobro por ítem y periodo; si corre dos veces, no se duplica.
2. `[Int]` Dado un ítem con promoción, entonces hasta `promo_until_period` usa el precio promocional y después el regular.
3. `[Int]` Dadas dos academias, entonces el job procesa cada una con su tenant fijado y no mezcla datos.
4. `[Int]` Dado un cambio de acudiente principal (HU-02.04), entonces los cobros pendientes conservan su responsable y las mensualidades nuevas usan el principal nuevo.
5. `[Int]` Dado un jugador INACTIVE o GRADUATED (HU-02.12), entonces el job no genera sus mensualidades; los cobros que ya tiene no cambian.

**Contrato:** sin endpoint público. Job recurrente de Hangfire (dentro de la API); en Development, disparable desde el panel de Hangfire.
**Notas técnicas:** idempotencia por el único `(enrollment_item_id, period)`; responsable = acudiente principal al generar.
**Impacto en arquitectura:** primer job de Hangfire; define cómo un proceso sin usuario fija el tenant para RLS (decisión pendiente en la [sección 9](../../open-questions.md)).
**Impacto en documentación:** ADR sobre la ejecución de jobs con RLS.
