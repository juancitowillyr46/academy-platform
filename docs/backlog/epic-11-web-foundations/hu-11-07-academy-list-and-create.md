# HU-11.07 Ver academias, crear una e invitar al dueño
MVP · M · Depende de: HU-11.03, HU-01.14, HU-01.09

Épica: [EP-11](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-11-07-academy-list-and-create

**Descripción:** como operador, quiero ver las academias y crear una con la invitación a su dueño, para no depender de Scalar.

**Criterios de aceptación**
1. `[M]` «Academias» es la del boceto W2: búsqueda por nombre, filtro por estado, páginas, y los avisos de lista vacía, sin resultados y error con «Reintentar» (W5).
2. `[Unit]` Dado el formulario de W3 válido, cuando crea, entonces crea la academia y, si quedó una invitación, la envía; el aviso dice si se envió o si el dueño ya puede entrar en la app.
3. `[Unit]` Dado que la academia se creó y el correo falló, entonces lo dice, no la crea de nuevo y la invitación se puede volver a enviar con «Reenviar».
4. `[Unit]` Mientras se envía, los botones quedan bloqueados; una dirección web repetida y los errores de validación se muestran en su campo sin perder lo escrito.
5. `[M]` «Reenviar» aparece solo con la invitación pendiente o vencida y confirma el envío.

**Contrato:** `GET` y `POST /api/v1/platform/tenants` (HU-01.14, HU-01.01) y `POST /api/v1/platform/tenants/{id}/owner-invitation/send` (HU-01.09).

**Notas técnicas:** la API no tiene protección contra crear dos veces la misma academia; en el panel basta con bloquear el botón.
**Impacto en arquitectura:** —
**Impacto en documentación:** —
