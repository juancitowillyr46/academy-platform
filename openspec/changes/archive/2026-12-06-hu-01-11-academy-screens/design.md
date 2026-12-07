## Contrato

Sin rutas nuevas. Usa lo que ya existe:
- `GET · PUT /api/v1/tenants/{tenantId}/legal-profile` (HU-01.07): `GET` OWNER y ADMIN, `PUT` OWNER.
- `GET /members` (OWNER, ADMIN) y `PATCH /members/{memberId}` `{ status }` (OWNER; `409 LAST_OWNER`) (HU-01.05).
- `GET /invitations?status=PENDING` y `POST /invitations` (OWNER, ADMIN) (HU-01.03).

El rol de la sesión sale de la academia activa (`list_my_tenants`, HU-10.05), como hoy en Inicio.

## Decisiones

- **Rutas**: `(tabs)/academy.tsx` (pestaña 18), `academy/legal.tsx` (20), `academy/members.tsx` (21 con su hoja 21b) e `academy/invite.tsx` (22). Las pantallas van en `src/features/academy/`.
- **«Cambiar de academia» y «Salir»** salen de Inicio y pasan a «Tu cuenta», como anunciaba HU-02.15.
- **Componentes compartidos**: `ActionsSheet`, `FormScreen` y `ChoiceField` pasan de `features/players` a `shared/ui`; la hoja recibe acciones genéricas (`{ title, detail, danger, onPress }`). Es mover código, no crear una abstracción: ahora los usan dos funciones.
- **Municipios**: `packages/domain/src/municipalities/` tiene los datos (código, municipio, departamento) sacados de la DIVIPOLA del DANE, con su fuente y su fecha en un comentario, y `searchMunicipalities(text)`, que compara sin tildes ni mayúsculas. La API ya valida los 5 dígitos; no se agrega ruta. La fuente y el número de municipios se verifican al descargarla.
- **Etiquetas de rol**: `roleLabel(role)` en `packages/domain`, usada también en elegir academia.
- **Conceptos y paquetes**: la fila no se muestra hasta EP-04 (sin datos falsos).
- **Ajustes tras la prueba en el celular (2026-12-06)**: el color de marca deja de aplicarse en la app (`BrandProvider` usa siempre el azul) y en la página de invitación (`app.js` no agrega `brand-*`); la API no cambia y sigue entregando `primaryColor` para HU-08.01. El celular de la página usa el mismo formato que la app (`+57` + dígitos), así que la API tampoco cambia. Los avisos usan el que ya existe (`useAcademyNotice`); la nota informativa es un componente nuevo de `shared/ui` porque la usan varias pantallas.
