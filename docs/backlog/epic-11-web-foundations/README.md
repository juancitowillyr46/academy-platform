# EP-11 — Fundaciones de la web

**Estado:** En curso · **Prioridad:** MVP (panel del operador, ADR 0036); el resto Post-MVP

**Descripción**
Dejar lista la base de la web y, sobre ella, el panel del operador.
- **Incluye:** proyecto Angular 22 + PrimeNG 22 + Tailwind CSS v4 ([6.4](../../conventions.md#64-convenciones-del-frontend-angular)), cliente de la API, autenticación, interceptores y errores, y las pantallas del operador (bocetos W1 a W6).
- **No incluye por ahora:** pantallas de dentro de una academia (ADR 0031), marca blanca y despliegue.

**Criterios de aceptación**
- El operador entra, ve las academias, crea una con la invitación a su dueño, la suspende y la reactiva.

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| [HU-11.01](hu-11-01-web-project.md) | Proyecto Angular 22 con PrimeNG 22 y Tailwind CSS v4 | MVP | M | — | Pendiente |
| [HU-11.02](hu-11-02-api-client.md) | Cliente de la API en la web | MVP | S | HU-11.01 | Pendiente |
| [HU-11.04](hu-11-04-interceptors-errors.md) | Interceptores y manejo de errores | MVP | S | HU-11.02 | Pendiente |
| [HU-11.03](hu-11-03-operator-sign-in.md) | Entrar como operador | MVP | M | HU-11.04, HU-01.14 | Pendiente |
| [HU-11.07](hu-11-07-academy-list-and-create.md) | Ver academias, crear una e invitar al dueño | MVP | M | HU-11.03, HU-01.14, HU-01.09 | Pendiente |
| [HU-11.08](hu-11-08-suspend-screens.md) | Suspender y reactivar desde el panel | MVP | S | HU-11.07, HU-01.15 | Pendiente |
| HU-11.05 | Contexto de academia y marca | Post-MVP | M | HU-11.03 | Pendiente |
| HU-11.06 | Despliegue de la web | Post-MVP | M | HU-00.08 | Pendiente |

Las historias sin archivo están *por refinar*. La web sigue la [sección 6.4](../../conventions.md#64-convenciones-del-frontend-angular) (la llave `PRIMEUI_LICENSE_KEY` nunca entra al repositorio) y las pruebas mínimas de 6.3.
