## Contrato

Sin rutas nuevas. `403 TENANT_SUSPENDED` en cualquier ruta `/api/v1/tenants/{tenantId}/...`.

## Boceto 26b (aprobado el 2026-12-15)

Título «La academia está suspendida»; el nombre de la academia en una caja; «Por ahora no puedes usarla. Tus datos se conservan. Comunícate con soporte.»; abajo «Cambiar de academia» y «Salir».

## Cambios

- `shared/api/client.ts`: opción `onSuspended`. Se llama solo si la respuesta es 403 con `code = TENANT_SUSPENDED`, la ruta tiene `{tenantId}` y es la academia activa (una respuesta atrasada de otra no cuenta). El cuerpo se lee de una copia.
- `shared/tenant/active-tenant.ts`: estado `suspended: { tenantId, displayName } | null`, en memoria; se olvida al salir o al descartar el aviso.
- `shared/api/api.ts`: al suspenderse, guarda `suspended`, `clearActiveTenant()` y `queryClient.removeQueries()`.
- `app/_layout.tsx` y `app/suspended.tsx`: con sesión y `suspended`, solo esa ruta. La pantalla va en `features/tenant/`.
- «Cambiar de academia» aparece si `/me/tenants` trae alguna; descarta el aviso y sigue el camino normal (con una sola, entra directo).

## Decisión que necesita el Product Owner

Al abrir la app, `/me/tenants` ya no trae la academia suspendida y hoy se vuelve al selector **en silencio**; si llega antes que las demás llamadas, el aviso no se ve nunca.

**Propuesta:** cuando la academia activa desaparece de la lista, preguntar una vez por ella (`GET /api/v1/tenants/{tenantId}`). Si responde `TENANT_SUSPENDED`, se muestra el aviso; si no (miembro deshabilitado, 404), sigue como hoy. No se ha comprobado aún que el 403 llegue antes que el control de rol en esa ruta (lo esperado, por el orden de los filtros); lo confirma la primera prueba contra la API local.

La alternativa es aceptar que solo se avise si la suspensión ocurre con la app en uso.
