# HU-11.08 Suspender y reactivar desde el panel
MVP · S · Depende de: HU-11.07, HU-01.15

Épica: [EP-11](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-11-08-suspend-screens

**Descripción:** como operador, quiero suspender y reactivar una academia desde la lista, con una confirmación, para no hacerlo por error.

**Criterios de aceptación**
1. `[Unit]` Dada una academia activa, cuando confirma «Suspender» con un motivo, entonces la suspende y la lista muestra el estado nuevo; sin motivo no deja confirmar.
2. `[Unit]` Dada una academia suspendida, cuando confirma «Reactivar», entonces la reactiva y la lista se actualiza.
3. `[Unit]` Dado que el estado ya había cambiado (409), entonces lo avisa y recarga la lista.
4. `[M]` Los diálogos son los de los bocetos W4 y W5.

**Contrato:** `POST /api/v1/platform/tenants/{id}/suspend` y `/reactivate` (HU-01.15).

**Notas técnicas:** —
**Impacto en arquitectura:** —
**Impacto en documentación:** —
