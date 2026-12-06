# HU-02.16 Pantallas de editar datos y agregar acudiente
MVP · S · Depende de: HU-02.15, HU-02.10, HU-02.12, HU-02.03

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-02-16-edit-player-and-add-guardian-screens

**Descripción:** como owner o admin, quiero editar los datos de un jugador y, con mi equipo, agregarle un acudiente desde el celular, para mantener la ficha al día sin un computador.

**Criterios de aceptación**
1. `[M]` Dado un owner o admin, cuando abro "Editar datos" desde "Más", cambio nombres, documento o fecha de nacimiento (elegida en un calendario y mostrada como DD/MM/AAAA) y toco "Guardar cambios", entonces vuelvo a la ficha con los datos nuevos y el mensaje "Datos guardados" (HU-02.10).
2. `[M]` Dado un owner o admin, cuando cambio el estado (activo, inactivo, graduado) en la misma pantalla, entonces queda guardado y la ficha lo muestra (HU-02.12). Si los datos se guardan y el estado falla, la pantalla dice qué faltó y deja reintentar sin perder lo escrito.
3. `[M]` Dado un owner, admin o staff, cuando toco "Agregar" en los acudientes de la ficha y agrego un acudiente con documento, nombre, celular, parentesco y si recibe avisos, entonces queda en la ficha (HU-02.03).
4. `[M]` Dado un campo mal escrito o un error de la API (documento repetido, celular inválido), entonces el mensaje aparece en el campo y dice cómo corregirlo; los datos escritos no se pierden.
5. `[Int]` Dada la ficha (`GET /players/{playerId}`), entonces trae también `firstName` y `lastName`, para llenar el formulario de editar.
6. `[M]` Las pantallas siguen el sistema de diseño de 6.5: un campo por línea, teclado numérico en documento y celular, botón principal abajo con el verbo de la acción, sin barra inferior; las fechas se eligen en un calendario y la «×» de arriba cancela y vuelve.

**Contrato:** sin rutas nuevas. `GET /players/{playerId}` agrega `firstName` y `lastName`. Usa `PATCH /people/{personId}`, `PATCH /players/{playerId}` y `POST /players/{playerId}/guardians`.

**Notas técnicas:** pantallas 8 y 9 de los bocetos. Los documentos PPT, PEP y extranjero, el celular y el correo opcionales y "Ya está registrado, se usan sus datos" llegan con HU-02.13 y HU-02.14, que amplían estas pantallas. Pruebas: integración para el criterio 5; el resto, revisión manual (6.3). Decisiones de la evaluación (2026-12-05): nombres separados en la ficha, rama apilada sobre HU-02.15. Decisiones de la prueba en el celular (2026-12-06): las fechas se eligen en el calendario nativo (`@react-native-community/datetimepicker`), regla de 6.5 para todas las fechas, en lugar del texto DD/MM/AAAA; "Editar datos", "Guardar cambios" y "Datos guardados" reemplazan a "Corregir datos", "Guardar corrección" y "Datos corregidos" de la pantalla 8; la «×» de los bocetos en lugar de la flecha. Toca datos de menores: historia delicada.

**Impacto en arquitectura:** —
**Impacto en documentación:** [6.5](../../conventions.md#65-convenciones-del-móvil-expo--react-native) (campo de fecha con calendario).
