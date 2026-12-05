# HU-02.14 Buscar y ver acudientes
MVP · M · Depende de: HU-02.03, HU-02.08, HU-02.15 a HU-02.17

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

**Descripción:** como miembro, quiero buscar a un acudiente y ver su ficha, y saber si ya está registrado antes de agregarlo, para contactarlo rápido y no registrarlo dos veces.

**Criterios de aceptación**
1. `[Int]` Dado un texto, cuando busco acudientes, entonces recibo la lista paginada de los que coinciden por nombre o documento (sin tildes ni mayúsculas, como HU-02.08), con cuántos jugadores tiene a cargo.
2. `[Int]` Dado un tipo y un número de documento exactos, cuando busco, entonces recibo ese acudiente o una lista vacía; la app lo usa para mostrar "Ya está registrado, se usan sus datos".
3. `[Int]` Dado un acudiente, cuando veo su ficha, entonces recibo su contacto y sus jugadores a cargo, con parentesco, si es principal y si recibe avisos.
4. `[Int]` Dado un jugador (HU-02.08), entonces su ficha trae también la fecha en que se registró y, por cada acudiente, si recibe avisos.
5. `[Int]` Dado un VIEWER, entonces no recibe documento ni celular, igual que en HU-02.08.
6. `[Int]` Dado un acudiente borrado o de otra academia, cuando lo pido, entonces responde 404; la búsqueda no lo incluye.
7. `[M]` En el móvil, "Buscar" muestra también acudientes; tocar uno abre su ficha (boceto 10, sin su cuenta hasta HU-05.03); y al escribir el documento en agregar acudiente o inscribir aparece "Ya está registrado, se usan sus datos".

**Contrato**
- `GET /api/v1/tenants/{tenantId}/guardians?search=&documentType=&documentNumber=&page=&pageSize=` (todos los roles) → 200, lista paginada `{ id, fullName, documentType, documentNumber, phone, playersCount }`
- `GET /api/v1/tenants/{tenantId}/guardians/{guardianId}` (todos los roles) → 200 `{ id, fullName, documentType, documentNumber, phone, email, players: [{ playerId, fullName, relationship, isPrimary, receivesNotifications }] }`
- `GET /api/v1/tenants/{tenantId}/players/{playerId}` (HU-02.08) agrega `registeredAt` y `guardians[].receivesNotifications`.
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 404 `RESOURCE_NOT_FOUND`

**Notas técnicas:** misma búsqueda normalizada que HU-02.08 (`normalize_search`). La cuenta del acudiente (lo que debe) no va aquí: la trae HU-05.03. Origen: cruce de los bocetos del móvil con la API (pantallas Buscar, Ficha del jugador, Agregar acudiente, Inscribir paso 2 y Ficha del acudiente).

**Impacto en arquitectura:** —
**Impacto en documentación:** [5.4](../../data-model.md) (sin cambios de tablas) y [3.5](../../architecture.md#35-reparto-de-funcionalidades-móvil-y-web) (buscar y ver acudientes en el móvil).
