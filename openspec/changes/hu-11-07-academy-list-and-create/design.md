## Contrato

| Llamada | Para | Respuesta | Errores que se tratan |
|---|---|---|---|
| `GET /api/v1/platform/tenants?search&status&page&pageSize` | La lista | `{ items: [{ id, name, slug, status, createdAt, ownerEmail, ownerInvitation }], page, pageSize, totalCount, totalPages }` | cualquiera → aviso con «Reintentar» |
| `POST /api/v1/platform/tenants` `{ name, businessType, ownerEmail, slug }` | Crear | 201 `{ id, …, ownerMemberId, ownerInvitationId }` (uno de los dos es `null`) | 400 `VALIDATION_ERROR` · 409 `SLUG_TAKEN` |
| `POST /api/v1/platform/tenants/{id}/owner-invitation/send` | Enviar o reenviar | 200 `{ id, email, expiresAt }` | 503 `EMAIL_NOT_SENT` · 409 `NO_PENDING_INVITATION` · 403 `TENANT_SUSPENDED` |

`status`: `ACTIVE`, `SUSPENDED`. `ownerInvitation`: `PENDING`, `EXPIRED`, `null`. `businessType`: `ACADEMY`, `GYM`, `DAYCARE`, `OTHER` («Academia», «Gimnasio», «Guardería», «Otro»).

## Archivos

`features/academies/`: `academies.routes.ts`, `pages/academies.page.ts`, `components/create-academy.dialog.ts`, `data/academies.store.ts` (signals sobre `ApiClient`).

Referencia **solo visual**: [`pages/crud/crud.ts` de sakai-ng](https://github.com/primefaces/sakai-ng/blob/96d7149/src/app/pages/crud/crud.ts) (tabla y diálogo de PrimeNG). No se copia su código, su servicio de datos, su barra, la selección, la exportación ni el borrado. Si difiere del boceto, manda el boceto.

## Lista (W2)

- Columnas: **Academia** (nombre y `slug`), **Estado** («Activa» verde, «Suspendida» rojo), **Dueño** (correo y «Ya es miembro», «Invitación pendiente» o «Invitación vencida»), **Creada** («3 oct 2026»), **Acciones** («Reenviar»; HU-11.08 agrega las demás).
- Fecha en la zona `America/Bogota`: la lista no trae la zona de cada academia y todas son de Colombia.
- Búsqueda con espera de 300 ms; cambiar búsqueda o filtro vuelve a la página 1. 20 por página; pie «1–4 de 4 academias» con «Anterior» y «Siguiente».
- Una respuesta vieja no pisa a una nueva (`switchMap`).
- Textos de W5: «Todavía no hay academias. / Crea la primera para invitar a su dueño.» con «Crear academia»; «Ninguna academia coincide con la búsqueda.»; «No pudimos cargar las academias.» con «Reintentar».

## Crear (W3)

- Campos: «Nombre *», «Tipo de negocio *», «Correo del dueño *» (ayuda «Si no tiene cuenta, le llega una invitación válida por 7 días.»), «Dirección web (opcional)» (ayuda «Si la dejas vacía, se crea a partir del nombre.»). Vacía se envía `null`.
- En el navegador solo se exige lo obligatorio y la forma del correo; las demás reglas las da la API, en el campo de su `errors`. `SLUG_TAKEN` va en «Dirección web».
- Al enviar quedan bloqueados «Crear academia» y «Cancelar» (también el cierre del diálogo) durante las dos llamadas. La API no evita crear dos veces la misma academia.
- Avisos sobre la tabla (cajas de W5):
  - «Academia creada. Enviamos la invitación a {correo}.»
  - «Academia creada. {correo} ya puede entrar en la app.»
  - «La academia se creó, pero no pudimos enviar la invitación. Usa «Reenviar» en la lista.»

## Reenviar

Solo con `status = ACTIVE` y `ownerInvitation` `PENDING` o `EXPIRED`. El botón se bloquea mientras envía. Bien: «Enviamos la invitación a {correo}.» y se recarga. Mal: el mensaje del `ApiError` (y se recarga si es `NO_PENDING_INVITATION`).
