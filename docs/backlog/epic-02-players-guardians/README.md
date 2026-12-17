# EP-02 — Personas: jugadores y acudientes

**Estado:** En curso · **Prioridad:** MVP · **Esfuerzo:** 12 S + 8 M

**Descripción**
Registrar jugadores y sus acudientes cumpliendo la protección de datos de menores.
- **Incluye:** registrar jugador con acudiente principal, autorización de datos, buscar, acudiente adicional, cambiar el principal, quitar un acudiente, corregir datos, cambiar el estado, borrar, buscar, ver y editar acudientes, posiciones y pie dominante, género y carné de la liga, y sus pantallas del móvil.
- **No incluye:** salud, anonimización (Post-MVP).

**Criterios de aceptación**
- Juan y Sofía quedan registrados con María como acudiente principal y Andrés como secundario.
- Cada menor tiene su autorización GENERAL registrada.
- Un acudiente no se duplica si ya existe en la academia con el mismo documento.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| POST | `/api/v1/tenants/{tenantId}/players` | HU-02.01 |
| GET | `/api/v1/tenants/{tenantId}/players` · `/players/{playerId}` | HU-02.08 |
| GET · POST | `/api/v1/tenants/{tenantId}/consents` | HU-02.02 |
| POST | `/api/v1/tenants/{tenantId}/consents/{consentId}/revoke` | HU-02.02 |
| POST | `/api/v1/tenants/{tenantId}/players/{playerId}/guardians` | HU-02.03 |
| PATCH | `/api/v1/tenants/{tenantId}/players/{playerId}/guardians/{guardianId}` | HU-02.04 |
| GET | `/api/v1/tenants/{tenantId}/guardians` · `/guardians/{guardianId}` | HU-02.14 |
| GET | `/api/v1/tenants/{tenantId}/people/by-document?documentType={code}&documentNumber={number}` | HU-02.24 (contrato actualizado) |
| GET | `/api/v1/tenants/{tenantId}/guardians/phone-in-use?phone=%2B573101111111&exceptPersonId={uuid?}` | HU-02.24 |

| GET | `/api/v1/tenants/{tenantId}/players/document-in-use?documentType=TI&documentNumber=1098765432&exceptPlayerId={uuid?}` | HU-02.25 |

`by-document` devuelve `{ exact, otherTypes }`; cada persona contiene `phoneEnding` (últimos cuatro dígitos o `null`), sin `phone` completo. `phone-in-use` devuelve únicamente `{ inUse: bool }`, solo para OWNER, ADMIN y STAFF y dentro de la academia.

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| [HU-02.01](hu-02-01-register-player-with-guardian.md) | Registrar jugador con su acudiente principal | MVP | M | EP-01 | Hecha |
| [HU-02.02](hu-02-02-register-data-consent.md) | Registrar la autorización de datos | MVP | S | HU-02.01 | Hecha |
| [HU-02.08](hu-02-08-search-players.md) | Buscar y ver jugadores | MVP | S | HU-02.01 | Hecha |
| [HU-02.03](hu-02-03-link-additional-guardian.md) | Vincular un acudiente adicional | MVP | S | HU-02.01 | Hecha |
| [HU-02.04](hu-02-04-change-primary-guardian.md) | Cambiar el acudiente principal | MVP | S | HU-02.03 | Hecha |
| [HU-02.09](hu-02-09-unlink-guardian.md) | Quitar un acudiente de un jugador | MVP | S | HU-02.04 | Hecha |
| [HU-02.10](hu-02-10-edit-person.md) | Corregir los datos de una persona | MVP | S | HU-02.01 | Hecha |
| [HU-02.12](hu-02-12-change-player-status.md) | Cambiar el estado de un jugador | MVP | S | HU-02.01 | Hecha |
| [HU-02.11](hu-02-11-delete-person.md) | Borrar un jugador o un acudiente | MVP | M | HU-02.09 | Hecha |
| [HU-02.13](hu-02-13-documents-and-contact.md) | Ampliar los documentos y el contacto de las personas | MVP | M | HU-02.03, HU-02.04, HU-02.10, HU-02.19 | Hecha |
| [HU-02.14](hu-02-14-search-and-view-guardians.md) | Buscar y ver acudientes | MVP | M | HU-02.03, HU-02.08, HU-02.19 | Hecha |
| [HU-02.15](hu-02-15-search-and-player-file-screens.md) | Pantallas de inicio, buscar y ficha del jugador | MVP | M | HU-10.05, HU-02.08, HU-02.04, HU-02.09, HU-02.11 | Hecha |
| [HU-02.16](hu-02-16-edit-player-and-add-guardian-screens.md) | Pantallas de editar datos y agregar acudiente | MVP | S | HU-02.15, HU-02.10, HU-02.12, HU-02.03 | Hecha |
| [HU-02.17](hu-02-17-enroll-player-screens.md) | Pantallas de inscribir: jugador, acudiente y autorización | MVP | M | HU-02.15, HU-02.01, HU-02.02, HU-02.13, HU-02.14, HU-02.19 a HU-02.21 | Hecha |
| [HU-02.18](hu-02-18-concurrent-registration-error.md) | Corregir el error 500 al registrar el mismo jugador a la vez | MVP | S | HU-02.01 | Hecha |
| [HU-02.19](hu-02-19-player-screens-design-adjustments.md) | Ajustes de diseño de las pantallas de jugadores | MVP | M | HU-02.15, HU-02.16, HU-02.12, HU-01.11 | Hecha |
| [HU-02.05](hu-02-05-register-positions-and-foot.md) | Registrar posiciones y pie dominante | MVP | M | HU-02.19 | Hecha |
| [HU-02.20](hu-02-20-gender-and-league-card.md) | Registrar el género y el carné de la liga | MVP | S | HU-02.19, HU-02.10 | Hecha |
| [HU-02.21](hu-02-21-register-consent-from-player-file.md) | Registrar la autorización de datos desde la ficha | MVP | S | HU-02.02, HU-02.19 | Hecha |
| [HU-02.22](hu-02-22-edit-guardian.md) | Editar acudiente | MVP | S | HU-02.10, HU-02.13, HU-02.14, HU-02.19 | Hecha |
| [HU-02.23](hu-02-23-register-full-enrollment.md) | Registrar en una sola llamada todos los datos de la inscripción | MVP | M | HU-02.13, HU-02.20 | Hecha |
| [HU-02.24](hu-02-24-unique-phone.md) | Celular único por acudiente | MVP | M | HU-02.13, HU-02.22, HU-02.23, HU-04.12 | Hecha |
| [HU-02.25](hu-02-25-player-document-check.md) | Avisar al escribir el documento de un jugador ya registrado | MVP | S | HU-02.10, HU-02.17, HU-02.24 | Pendiente |
| [HU-02.06](hu-02-06-register-health-data.md) | Registrar datos de salud | Post-MVP | M | HU-02.02 | Pendiente |
| [HU-02.07](hu-02-07-anonymize-person.md) | Anonimizar una persona a solicitud | Post-MVP | M | HU-02.01 | Pendiente |

Cada historia con criterios tiene su archivo en esta carpeta (enlazado en la tabla). El estado vive solo en esta tabla.
