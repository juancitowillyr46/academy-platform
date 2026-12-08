# Design: HU-02.22 Editar acudiente

## Context

- Verificado: `PATCH /people/{personId}` exige OWNER o ADMIN, solo encuentra jugadores y acudientes de la academia (404 para el resto) y no vacía campos; la auditoría guarda los nombres de los campos, sin valores (HU-02.10).
- Verificado: las pruebas de `CorrectPerson` ya corrigen a un acudiente y prueban «A no escribe B».
- Verificado: `GET /guardians/{guardianId}` ya entrega `fullName` a todos los roles; separar el nombre no expone datos nuevos.

## Decisions

- Se reutiliza `PATCH /people/{personId}`; no hay ruta de acudientes para escribir.
- La pantalla envía solo lo que cambió y `birthDate` y `gender` en `null`.
- Ruta `app/(app)/guardians/[guardianId]/` con `index.tsx` y `edit.tsx`.
- «Editar» se oculta por rol en la app; quien decide es la API.

## Risks / Trade-offs

- [Abrir la ruta de edición por enlace sin ser OWNER o ADMIN] → la pantalla se ve, pero guardar responde 403.
- [Dos personas editan a la vez] → gana la última en cada campo (HU-02.10, criterio 8).
- [El cambio afecta todas las fichas donde está la persona] → es la misma persona; es lo esperado.
