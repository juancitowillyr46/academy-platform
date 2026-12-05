# HU-01.11 Pantallas de la academia: datos legales, miembros e invitar
MVP · M · Depende de: HU-10.05, HU-01.03, HU-01.05, HU-01.07

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner o admin, quiero gestionar los datos legales y el equipo de mi academia desde el celular, para no depender de la plataforma (ADR 0031).

**Criterios de aceptación**
1. `[M]` Dada la pestaña "Academia", entonces un owner o admin ve datos legales, miembros (cuántos activos y cuántas invitaciones pendientes), su rol, cambiar de academia y salir; un staff o viewer solo ve su rol, cambiar de academia y salir.
2. `[M]` Dado un owner, cuando completa los datos legales y guarda, entonces quedan guardados (HU-01.07); un admin los ve sin poder cambiarlos.
3. `[M]` Dado un owner o admin, cuando abre "Miembros", entonces ve los miembros con su rol y estado, y las invitaciones pendientes con su vencimiento.
4. `[M]` Dado un owner, cuando deshabilita o reactiva a un miembro, entonces confirma con su consecuencia ("No podrá entrar; lo que registró se conserva") y la lista se actualiza; si es el último owner, ve el mensaje de `LAST_OWNER` (HU-01.05).
5. `[M]` Dado un owner o admin, cuando invita con un correo y un rol explicado en palabras ("Administrador", "Staff", "Solo consulta"), entonces aparece en las invitaciones pendientes y el mensaje dice "Invitación enviada" (HU-01.03).
6. `[M]` Las pantallas siguen el sistema de diseño de 6.5 en modo claro y oscuro, con estados de carga, vacío y error.

**Contrato:** sin rutas nuevas. Usa `GET · PUT /legal-profile`, `GET /members`, `PATCH /members/{memberId}` y `GET · POST /invitations`.

**Notas técnicas:** pantallas 18, 20, 21 y 22 de los bocetos. Quedan fuera: cambiar el nombre (HU-01.10, que agrega su pantalla 19), cancelar una invitación (HU-01.06, Post-MVP; por decidir si entra al MVP) y conceptos y paquetes (EP-04). Pruebas: solo revisión manual (6.3).

**Impacto en arquitectura:** —
**Impacto en documentación:** [3.5](../../architecture.md#35-reparto-de-funcionalidades-móvil-y-web) (pantallas construidas).
