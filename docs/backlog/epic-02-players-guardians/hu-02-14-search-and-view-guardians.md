# HU-02.14 Buscar y ver acudientes
MVP · M · Depende de: HU-02.03, HU-02.08, HU-02.19

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-02-14-search-and-view-guardians

**Descripción:** como miembro, quiero buscar a un acudiente y ver su ficha, y saber si ya está registrado antes de agregarlo, para contactarlo rápido y no registrarlo dos veces.

**Criterios de aceptación**
1. `[Int]` Dado un texto, cuando busco acudientes, entonces recibo la lista paginada de los que coinciden por nombre o documento (sin tildes ni mayúsculas, como HU-02.08), con cuántos jugadores tiene a cargo, sus `firstName` y `lastName` y, de cada jugador a cargo, el nombre y el parentesco, del mayor al menor. Esto lo reciben todos los roles, también VIEWER (ya lo ve en la ficha del acudiente), y nunca de otra academia.
2. `[Int]` Dado un owner, admin o staff, un tipo y un número de documento exactos, cuando busco, entonces recibo ese acudiente o una lista vacía; la app lo usa para mostrar "Ya está registrado, se usan sus datos". Un VIEWER que busca por documento recibe 403 `INSUFFICIENT_ROLE`.
3. `[Int]` Dado un acudiente, cuando veo su ficha, entonces recibo su contacto y sus jugadores a cargo, con parentesco, si es principal y si recibe avisos.
4. `[Int]` Dado un jugador (HU-02.08), entonces su ficha trae también, por cada acudiente, si recibe avisos.
5. `[Int]` Dado un VIEWER, entonces no recibe documento, celular ni correo de los acudientes, igual que en HU-02.08.
6. `[Int]` Dado un acudiente borrado o de otra academia, cuando lo pido, entonces responde 404; la búsqueda no lo incluye.
7. `[M]` En el móvil, "Buscar" (boceto 4) muestra también los acudientes que coinciden, como "Apellidos, Nombres" (letras como en HU-02.19) y con su parentesco y sus jugadores ("Mamá de Tomás y Sofía"); tocar uno abre su ficha (boceto 10: contacto en una columna, como la ficha del jugador de HU-02.19, con la etiqueta del documento según su tipo y los botones de llamar, WhatsApp y correo; jugadores a cargo; "Editar" es de HU-02.22; "Lo que debe" llega con HU-05.03 y no se muestra antes); en "Ver ficha" de las acciones del acudiente (boceto 7b) también; y al escribir el documento en agregar acudiente (boceto 9) aparece "Ya está registrado, se usan sus datos" sin pedir de nuevo nombres ni celular.

8. `[M]` La ficha de un acudiente sin jugadores muestra el bloque vacío de HU-02.19 con "No tiene jugadores a cargo"; en Buscar, si no coincide ningún jugador pero sí acudientes, salen solo los acudientes, y el bloque "No encontramos a nadie" aparece cuando no coincide ninguno de los dos.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/guardians?search=&documentType=&documentNumber=&page=&pageSize=` → 200, lista paginada `{ id, fullName, firstName, lastName, documentType, documentNumber, phone, playersCount, players: [{ firstName, relationship }] }`. `search`: todos los roles; `documentType` y `documentNumber` (juntos): OWNER, ADMIN y STAFF.
- `GET /api/v1/tenants/{tenantId}/guardians/{guardianId}` (todos los roles) → 200 `{ id, fullName, documentType, documentNumber, phone, email, players: [{ playerId, fullName, relationship, isPrimary, receivesNotifications }] }`
- `GET /api/v1/tenants/{tenantId}/players/{playerId}` (HU-02.08) agrega `guardians[].receivesNotifications`.
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`

**Notas técnicas:** texto de la fila: "Mamá de", "Papá de", "Abuelo o abuela de", "Tío o tía de" y, para `OTHER`, "Acudiente de"; los nombres se unen con "," y "y" ("e" antes del sonido i); con parentescos distintos, un grupo por parentesco separado por ";"; para `SELF`, "El mismo jugador". Misma búsqueda normalizada que HU-02.08 (`normalize_search`). La cuenta del acudiente (lo que debe) no va aquí: la trae HU-05.03. La fecha de ingreso del jugador (antes `registeredAt` aquí) es `joinedAt` de HU-02.19. "Ya está registrado" en el paso 2 de inscribir pasa a HU-02.17 con el flujo «Inscribir». Buscar por documento exacto solo para quien puede registrar personas, porque revela si alguien existe aunque oculte el número (decisión del Product Owner, 2026-12-06). Origen: cruce de los bocetos del móvil con la API (pantallas Buscar, Ficha del jugador, Agregar acudiente y Ficha del acudiente). Rutas nuevas con datos personales: historia delicada.

**Impacto en arquitectura:** —
**Impacto en documentación:** [5.4](../../data-model.md) (sin cambios de tablas) y [3.5](../../architecture.md#35-reparto-de-funcionalidades-móvil-y-web) (buscar y ver acudientes en el móvil).
