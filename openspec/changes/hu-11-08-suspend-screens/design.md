## Contrato

| Llamada | Cuerpo | Respuesta | Errores que se tratan |
|---|---|---|---|
| `POST /api/v1/platform/tenants/{id}/suspend` | `{ reason }` (1 a 500, se recorta) | 200 `{ id, status }` | 400 `VALIDATION_ERROR` · 404 `RESOURCE_NOT_FOUND` · 409 `TENANT_ALREADY_SUSPENDED` |
| `POST /api/v1/platform/tenants/{id}/reactivate` | — | 200 `{ id, status }` | 404 · 409 `TENANT_NOT_SUSPENDED` |

## Pantallas

- Acciones de cada fila: activa → «Reenviar» (si aplica) y «Suspender»; suspendida → solo «Reactivar».
- **Suspender (W4):** título «¿Suspender {nombre}?», texto «Su equipo no podrá entrar desde ya. No se borra ningún dato y puedes reactivarla cuando quieras.», «Motivo *» (máximo 500) con «Solo lo ven los operadores.», «Cancelar» y «Suspender academia» en rojo (`#B42318`).
- **Reactivar (W5):** «¿Reactivar {nombre}?», «Su equipo vuelve a entrar y todo queda como estaba.», «Cancelar» y «Reactivar academia».
- Mientras se envía, los dos botones quedan bloqueados y el diálogo no se cierra.
- 200: cierra y recarga la lista en la misma página y filtros.
- 404 y 409: cierra, muestra el mensaje del `ApiError` sobre la tabla y recarga.
- 400: el mensaje en «Motivo», sin perder el texto. Otro error: el mensaje dentro del diálogo, que sigue abierto.

Archivos en `features/academies/`: `components/suspend-academy.dialog.ts`, `components/reactivate-academy.dialog.ts`; las llamadas en `data/academies.store.ts`.
