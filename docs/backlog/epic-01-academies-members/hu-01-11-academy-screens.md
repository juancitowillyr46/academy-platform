# HU-01.11 Pantallas de la academia: datos legales, miembros e invitar
MVP · M · Depende de: HU-10.05, HU-01.03, HU-01.05, HU-01.07

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica
Cambio: openspec/changes/hu-01-11-academy-screens

**Descripción:** como owner o admin, quiero gestionar los datos legales y el equipo de mi academia desde el celular, para no depender de la plataforma (ADR 0031).

**Criterios de aceptación**
1. `[M]` Dada la pestaña "Academia" (boceto 18), entonces arriba se ven las iniciales y el nombre de la academia y "Tu rol: <rol>"; un owner o admin ve el bloque "Tu academia" (datos legales y miembros, con cuántos activos y cuántas invitaciones pendientes) y el bloque "Tu cuenta" (cambiar de academia y salir); un staff o viewer solo ve su rol y "Tu cuenta". Los roles se muestran sin género en toda la app: "Dueño(a)", "Administrador(a)", "Staff" y "Solo consulta".
2. `[M]` Dado un owner, cuando completa los datos legales (boceto 20) y toca "Guardar cambios", entonces quedan guardados (HU-01.07); un admin los ve sin poder cambiarlos. La pantalla dice que salen en los recibos de pago; el tipo, el número y el DV del documento van en una línea; el régimen y el municipio se eligen de una lista; el teléfono es opcional y lleva fijo "+57" con la bandera. Una academia sin datos legales abre el formulario vacío.
3. `[M]` Dado un owner o admin, cuando abre "Miembros" (boceto 21), entonces ve los miembros con sus iniciales, su rol y, si lo está, la etiqueta "Deshabilitada", y las invitaciones pendientes con su rol y su vencimiento ("vence el 11-DIC-2026"). Las filas no tienen botones: las que tienen acciones muestran "›".
4. `[M]` Dado un owner, cuando toca a otro miembro, entonces se abre la hoja de acciones (boceto 21b) con "Deshabilitar a <nombre>", que pide confirmación con su consecuencia ("No podrá entrar; lo que registró se conserva"), o "Reactivar a <nombre>", sin confirmación; la lista se actualiza. Si es el último owner, ve el mensaje de `LAST_OWNER` (HU-01.05). Su propia fila no tiene acciones, y para un admin las filas de miembros tampoco.
5. `[M]` Dado un owner o admin, cuando invita (boceto 22) con un correo y un rol elegido en tarjetas explicadas en palabras ("Administrador(a)", "Staff", "Solo consulta") y toca "Enviar invitación", entonces aparece en las invitaciones pendientes y el mensaje dice "Invitación enviada" (HU-01.03).
6. `[M]` Las pantallas siguen el sistema de diseño de 6.5 en modo claro y oscuro, con estados de carga, vacío y error.
7. `[Unit]` Dado un texto, la lista de municipios (DIVIPOLA del DANE, en `packages/domain`) encuentra los que coinciden por nombre o departamento, sin importar tildes ni mayúsculas, y cada uno da su código de 5 dígitos, que es lo que se guarda.

**Contrato:** sin rutas nuevas. Usa `GET · PUT /legal-profile`, `GET /members`, `PATCH /members/{memberId}` y `GET · POST /invitations`.

**Notas técnicas:** pantallas 18, 20, 21, 21b y 22 de los bocetos, con el diseño aprobado el 2026-12-06 (flujo Academia, ADR 0035). Quedan fuera: cambiar el nombre (HU-01.10, que agrega la fila "Datos de la academia" y su pantalla 19), cancelar una invitación (HU-01.06, que agrega su hoja de acciones) y conceptos y paquetes (EP-04: la fila no se muestra hasta que exista). Cambiar el rol de un miembro no está en el MVP (sin historia ni API). La lista de municipios es fija en el código porque cambia muy poco; no hay ruta nueva. Sale de la DIVIPOLA publicada por el DANE (datos públicos) y el archivo dice su fuente y su fecha (decisión del Product Owner, 2026-12-06). Pruebas: revisión manual (6.3) y la unitaria de la lista de municipios.

**Impacto en arquitectura:** —
**Impacto en documentación:** [3.5](../../architecture.md#35-reparto-de-funcionalidades-móvil-y-web) (pantallas construidas); [5.4](../../data-model.md#54-diccionario-de-datos) (`tenant_legal_profiles.city_code`: de la lista DIVIPOLA de la app).
