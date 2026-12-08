# HU-02.22 Editar acudiente
MVP · S · Depende de: HU-02.10, HU-02.13, HU-02.14, HU-02.19

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/mobile-players, openspec/specs/players

**Descripción:** como owner o admin, quiero corregir los datos de un acudiente desde su ficha, para mantener al día cómo contactarlo.

**Criterios de aceptación**
1. `[M]` Dado un owner o admin, la ficha del acudiente (boceto 10) tiene "Editar" en "Contacto", que abre "Editar a <primer nombre>" (boceto 10b): nombres, apellidos, tipo y número de documento, celular y correo, con los datos guardados. Un staff o viewer no ve "Editar".
2. `[M]` Al guardar se envía solo lo que cambió, en una sola llamada, y vuelve a la ficha con "Datos guardados"; sin cambios, vuelve sin llamar. El celular y el correo se cambian, no se borran (HU-02.13); un celular de otro país se muestra con su código, sin el "+57". Un rechazo de la API sale en su campo.
3. `[Int]` Dada la ficha (`GET /guardians/{guardianId}`), entonces trae `firstName` y `lastName` para todos los roles, para llenar el formulario sin partir `fullName`.

**Contrato:** `GET /api/v1/tenants/{tenantId}/guardians/{guardianId}` (HU-02.14) agrega `firstName` y `lastName`. Se guarda con `PATCH /api/v1/tenants/{tenantId}/people/{personId}` (OWNER, ADMIN) sin cambios: roles, validaciones, errores, aislamiento y auditoría son los de HU-02.10 y HU-02.13. El id del acudiente es el de su persona.

**Notas técnicas:** boceto 10b. La fecha de nacimiento no se muestra en la ficha del acudiente y no se edita aquí. El parentesco, el principal y los avisos son del vínculo con cada jugador (HU-02.04), no de esta pantalla. La persona es una sola: si el acudiente es también jugador, o tiene varios jugadores a cargo, el cambio se ve en todas sus fichas. Pruebas: integración para el criterio 3; el resto, revisión manual en el celular (6.3). Pedida por el Product Owner en la prueba en el celular (2026-12-07). Datos personales y permisos: historia delicada.

**Impacto en arquitectura:** —
**Impacto en documentación:** [3.5](../../architecture.md#35-reparto-de-funcionalidades-móvil-y-web) (editar acudiente en el móvil).
