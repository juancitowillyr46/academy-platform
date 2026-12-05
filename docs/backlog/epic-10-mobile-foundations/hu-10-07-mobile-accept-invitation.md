# HU-10.07 Aceptar una invitación desde el móvil
MVP · M

Épica: [EP-10](README.md) · Estado: ver la tabla de la épica

**Descripción:** como invitado, quiero abrir el enlace de la invitación en el celular, crear mi cuenta o iniciar sesión y aceptarla, para entrar a la academia.

**Criterios de aceptación**
*Por detallar al planearla: registro con correo y contraseña, confirmación del correo en la nube, pantalla `(auth)/invite/[token]` y llamada a `POST /api/v1/invitations/{token}/accept` (HU-01.04).*

**Descartada (2026-12-05):** el Product Owner eligió que el enlace abra una página web servida por la API donde el invitado se une y acepta (ADR 0034). La reemplaza [HU-01.13](../epic-01-academies-members/hu-01-13-web-join-with-invitation.md); la app no necesita pantallas de invitación.

**Notas técnicas:** viene de HU-10.03, que dejó fuera el registro (decisión del Product Owner, 2026-12-05).
