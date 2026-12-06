# HU-02.15 Pantallas de inicio, buscar y ficha del jugador
MVP · M · Depende de: HU-10.05, HU-02.08, HU-02.04, HU-02.09, HU-02.11

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-02-15-search-and-player-file-screens

**Descripción:** como miembro, quiero buscar a un jugador desde el celular y ver su ficha con sus acudientes, para atender rápido a una familia en la cancha.

**Criterios de aceptación**
1. `[M]` Dado el inicio, entonces muestra cuántos jugadores activos hay, el aviso "N jugadores sin autorización de datos" (solo activos; abre Buscar con ese filtro) y el botón Buscar. La barra inferior tiene Inicio y Buscar. El botón Inscribir lo agrega HU-02.17; Cobros y el recaudo, EP-05; Academia, HU-01.11 (hasta entonces "Cambiar de academia" y "Salir" siguen en el inicio). Nada de eso se muestra antes, ni con datos de prueba.
2. `[M]` Dado un texto en "Buscar", entonces la lista muestra los jugadores que coinciden por nombre o documento (HU-02.08), con su edad (calculada por la API en la zona horaria de la academia), su acudiente principal, su estado y el aviso "Falta autorización de datos" si no tiene una vigente; por defecto solo los activos, con el filtro "Todos" para ver el resto. La lista carga más al bajar. El teclado se cierra al deslizar la lista, al tocar fuera del campo o con la tecla «Buscar», y una «×» en el campo borra el texto.
3. `[M]` Dado un jugador, cuando lo toco, entonces veo su ficha como la pantalla 5 de los bocetos: sus iniciales, su nombre, su estado y su edad; luego los datos del jugador en dos columnas (etiqueta arriba, valor abajo) y los acudientes (con llamar y escribir por WhatsApp si tienen celular), cada sección con su ícono; y, cuando exista EP-05, lo pendiente por pagar.
4. `[M]` Dado un owner o admin, cuando toco un acudiente en la ficha, entonces veo sus acciones: hacerlo principal (HU-02.04, si no lo es) y quitarlo (HU-02.09); cuando abro "Más" (texto), puedo borrar al jugador (HU-02.11). Quitar y borrar piden confirmación y dicen su consecuencia. "Editar datos" lo agrega HU-02.16.
5. `[M]` Dado un STAFF o VIEWER, entonces no ve las acciones que no puede hacer; un VIEWER no ve documentos, celulares ni el aviso de autorización (como la API).
6. `[M]` Dado un error de la API (por ejemplo, 409 al borrar un jugador con autorización vigente), entonces la pantalla muestra el mensaje en español de `packages/domain` y la ficha no cambia.
7. `[Int]` Dada la búsqueda (HU-02.08), entonces cada jugador trae `hasActiveConsent` (si tiene una autorización GENERAL sin revocar) y `age` (años cumplidos hoy en la zona horaria de la academia; `null` sin fecha de nacimiento), y el filtro `withoutConsent=true` devuelve solo los que no tienen esa autorización, para el aviso del inicio. Otra academia no cuenta. Para un VIEWER, que no puede leer autorizaciones, `hasActiveConsent` es `null` y `withoutConsent` responde 403 `INSUFFICIENT_ROLE`. La ficha (`GET /players/{playerId}`) también trae `age`.
8. `[M]` Las pantallas siguen el sistema de diseño de [6.5](../../conventions.md#65-convenciones-del-móvil-expo--react-native) en modo claro y oscuro, con estados de carga, vacío ("No hay jugadores con ese nombre") y error.

**Contrato:** `GET /api/v1/tenants/{tenantId}/players` (HU-02.08) agrega `age` y `hasActiveConsent` (`null` para VIEWER) a cada jugador y el filtro `withoutConsent` (VIEWER → 403 `INSUFFICIENT_ROLE`). `GET /players/{playerId}` agrega `age`. Usa además `GET /players/{playerId}`, `PATCH` y `DELETE /players/{playerId}/guardians/{guardianId}` y `DELETE /players/{playerId}`.

**Notas técnicas:** pantallas 3, 4, 5 y 7 de los bocetos; los activos salen del `totalCount` de la búsqueda con `status=ACTIVE`. Lo que todavía no da la API queda fuera y lo agrega su historia: acudientes en la búsqueda y ficha del acudiente (HU-02.14), deuda en la lista y en la ficha (EP-05). Pruebas: integración para el criterio 7; el resto, revisión manual en el celular (6.3). Toca datos de menores (autorización): historia delicada. El aviso de autorización en la lista lo decidió el Product Owner (2026-12-04). Decisiones de la evaluación (2026-12-05): VIEWER sin aviso de autorización; sin botones hacia pantallas que no existen; barra inferior solo con Inicio y Buscar; el aviso cuenta solo activos; la autorización en la ficha queda fuera; la edad la calcula la API. Decisiones de la prueba en el celular (2026-12-06): la ficha sigue la pantalla 5 (iniciales, dos columnas, íconos, "Más" como texto); las acciones de un acudiente se abren al tocar su fila y "Más" queda con las del jugador (cambia la pantalla 6); la autorización en la ficha la agrega HU-02.17; "En la academia desde" queda fuera hasta que una historia defina esa fecha; el teclado de Buscar se puede cerrar.

**Impacto en arquitectura:** —
**Impacto en documentación:** [3.5](../../architecture.md#35-reparto-de-funcionalidades-móvil-y-web) (pantallas construidas).
