# EP-01 — Academias, miembros y acceso

**Estado:** En curso · **Prioridad:** MVP · **Esfuerzo:** 6 S + 4 M

**Descripción**
Que una academia exista con su owner y sume a su equipo de forma segura.
- **Incluye:** crear academia, ver mis academias, invitar, aceptar, deshabilitar o reactivar, datos legales, nombre de la academia, cancelar invitaciones, y sus pantallas del móvil.
- **No incluye:** autorregistro de academias (HU-01.08, Post-MVP), marca blanca (EP-08), planes (EP-09).

**Criterios de aceptación**
- El operador crea Los Pumas desde Scalar con su owner.
- El owner invita a un entrenador; el entrenador acepta y solo ve Los Pumas.
- Un miembro deshabilitado recibe 404 al intentar entrar.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| POST | `/api/v1/platform/tenants` | HU-01.01 |
| GET | `/api/v1/platform/tenants` | HU-01.14 |
| POST | `/api/v1/platform/tenants/{id}/suspend` · `/reactivate` | HU-01.15 |
| GET | `/api/v1/me/tenants` | HU-01.02 |
| GET · POST | `/api/v1/tenants/{tenantId}/invitations` | HU-01.03 |
| POST | `/api/v1/platform/tenants/{id}/owner-invitation/send` | HU-01.09 |
| POST | `/api/v1/tenants/{tenantId}/invitations/{invitationId}/revoke` | HU-01.06 |
| POST | `/api/v1/invitations/{token}/accept` | HU-01.04 |
| GET · POST | `/api/v1/invitations/{token}` · `/api/v1/invitations/{token}/join` | HU-01.12 |
| GET | `/api/v1/tenants/{tenantId}/members` | HU-01.05 |
| PATCH | `/api/v1/tenants/{tenantId}/members/{memberId}` | HU-01.05 |
| GET · PUT | `/api/v1/tenants/{tenantId}/legal-profile` | HU-01.07 |
| GET · PATCH | `/api/v1/tenants/{tenantId}` | HU-01.10 |
| POST | `/api/v1/tenants` (autorregistro) | HU-01.08 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| [HU-01.01](hu-01-01-create-academy.md) | Crear academia con su owner | MVP | M | HU-00.01 a HU-00.07, HU-00.10 | Hecha |
| [HU-01.02](hu-01-02-list-my-academies.md) | Ver mis academias | MVP | S | HU-01.01 | Hecha |
| [HU-01.03](hu-01-03-invite-member.md) | Invitar a un miembro | MVP | M | HU-01.01 | Hecha |
| [HU-01.09](hu-01-09-send-owner-invitation.md) | Enviar la invitación del owner | MVP | S | HU-01.03 | Hecha |
| [HU-01.04](hu-01-04-accept-invitation.md) | Aceptar una invitación | MVP | M | HU-01.03 | Hecha |
| [HU-01.12](hu-01-12-join-with-invitation.md) | Unirse a una academia con una invitación | MVP | M | HU-01.04 | Hecha |
| [HU-01.13](hu-01-13-web-join-with-invitation.md) | Página web para unirse con una invitación | MVP | M | HU-01.12 | Hecha |
| [HU-01.05](hu-01-05-disable-or-reactivate-member.md) | Deshabilitar o reactivar un miembro | MVP | S | HU-01.04 | Hecha |
| [HU-01.07](hu-01-07-manage-legal-profile.md) | Gestionar datos legales | MVP | S | HU-01.01 | Hecha |
| [HU-01.10](hu-01-10-edit-academy-name.md) | Cambiar el nombre de la academia | MVP | S | HU-01.01, HU-01.11 | Hecha |
| [HU-01.11](hu-01-11-academy-screens.md) | Pantallas de la academia: datos legales, miembros e invitar | MVP | M | HU-10.05, HU-01.03, HU-01.05, HU-01.07 | Hecha |
| [HU-01.06](hu-01-06-revoke-invitation.md) | Cancelar una invitación | MVP | S | HU-01.03, HU-01.11 | Hecha |
| [HU-01.14](hu-01-14-list-platform-academies.md) | Listar las academias (operador) | MVP | S | HU-01.01, HU-01.09 | Pendiente |
| [HU-01.15](hu-01-15-suspend-reactivate-academy.md) | Suspender y reactivar una academia | MVP | M | HU-01.14 | Pendiente |
| [HU-01.16](hu-01-16-mobile-suspended-notice.md) | Aviso de academia suspendida en el móvil | MVP | S | HU-01.15 | Pendiente |
| [HU-01.08](hu-01-08-register-my-academy.md) | Registrar mi academia (autorregistro) | Post-MVP | M | EP-09, HU-03.05 | Pendiente |

Cada historia con criterios tiene su archivo en esta carpeta (enlazado en la tabla). El estado vive solo en esta tabla.
