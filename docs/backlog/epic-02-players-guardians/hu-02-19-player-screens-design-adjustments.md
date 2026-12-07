# HU-02.19 Ajustes de diseño de las pantallas de jugadores
MVP · M · Depende de: HU-02.15, HU-02.16, HU-02.12, HU-01.11

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-02-19-player-screens-design-adjustments

**Descripción:** como miembro, quiero que buscar, la ficha y los formularios de jugadores sigan el diseño aprobado del flujo «Buscar y fichas», para encontrar y mantener los datos de un jugador con menos pasos y sin dudas sobre qué es obligatorio.

**Criterios de aceptación**
1. `[M]` Dado "Buscar" (boceto 4), entonces el campo ocupa todo el ancho, sin "Cancelar" (la «×» borra el texto); las filas no muestran el aviso de autorización y hay un filtro "Sin autorización" junto a "Activos" y "Todos"; "Ver" en el aviso del inicio abre Buscar con ese filtro. Un VIEWER no ve el filtro "Sin autorización".
2. `[M]` Dada la ficha (boceto 5), entonces muestra dos secciones con su ícono: "Datos personales" (documento y nacimiento) y "Datos del jugador" ("En la academia desde"), en dos columnas; un dato sin valor dice "Sin registrar" en gris, nunca queda vacío. Las secciones que agregan otras historias (celular, correo, género, posición, pie, carné, autorización) usan este mismo formato.
3. `[M]` Dado un owner o admin, cuando toca "Editar" en "Datos personales", entonces abre "Datos personales de <nombre>" (boceto 8: nombres, apellidos, documento y fecha de nacimiento); cuando toca "Editar" en "Datos del jugador", abre "Datos de jugador de <nombre>" (boceto 8b: "En la academia desde" y estado). Cada pantalla guarda con una sola llamada y vuelve a la ficha con "Datos guardados". "Más" (boceto 7) queda solo con "Borrar". Un staff o viewer no ve "Editar".
4. `[Int]` Dada la ficha (`GET /players/{playerId}`), entonces trae `joinedAt` (fecha en que entró a la academia) para todos los roles.
5. `[Int]` Dado `PATCH /players/{playerId}`, cuando un owner o admin envía `joinedAt`, entonces se guarda; no puede ser futura ni anterior a la fecha de nacimiento → 400 `VALIDATION_ERROR` en `joinedAt`. Lo que no se envía no cambia; `status` sigue igual que en HU-02.12.
6. `[M]` En todos los formularios de la app, cada lista de opciones (tipo de documento, parentesco, estado, régimen, municipio) es un campo de una línea que abre la misma hoja (boceto 11b): título del campo, una fila por opción con su detalle, marca en la elegida; se cierra al elegir. Con más de 10 opciones, la hoja trae un buscador arriba. Las pastillas quedan solo para la autorización de datos.
7. `[M]` En todos los formularios de la app, las etiquetas no dicen "(opcional)"; los obligatorios llevan " *" y, bajo el título, la nota "Los campos con * son obligatorios."; un opcional con valor se valida igual que uno obligatorio. Incluye "Datos legales" (boceto 20).
8. `[M]` Varias notas informativas seguidas van como párrafos bajo un solo ícono (boceto 8b).

**Contrato:** `GET /players/{playerId}` agrega `joinedAt` (fecha ISO). `PATCH /players/{playerId}` (HU-02.12) acepta `joinedAt` además de `status`; los dos opcionales, al menos uno. Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`.

**Notas técnicas:** bocetos 4, 5, 7, 8, 8b, 11b y 20 aprobados el 2026-12-06 (flujo 31). `players.joined_at` ya existe (fecha de registro); ahora se puede corregir para jugadores que llegan con años en la academia. La hoja de opciones es `PickerSheet` de `features/academy`, que pasa a `src/shared/ui` (ya tiene buscador; la selección múltiple la agrega HU-02.05). "Editar datos" sale de "Más" (cambia el criterio 1 de HU-02.16) y el aviso de cada fila sale de Buscar (cambia la decisión del 2026-12-04 de HU-02.15). Pruebas: integración para los criterios 4 y 5; el resto, revisión manual en el celular (6.3).

**Impacto en arquitectura:** —
**Impacto en documentación:** [6.5](../../conventions.md#65-convenciones-del-móvil-expo--react-native) (selector de opciones en una hoja con buscador desde 11 opciones; obligatorios con " *" y su nota, sin "(opcional)"; "Sin registrar"; notas seguidas bajo un ícono; Buscar sin "Cancelar") y [3.5](../../architecture.md#35-reparto-de-funcionalidades-móvil-y-web) (pantallas construidas).
