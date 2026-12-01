# EP-11 — Fundaciones de la web

**Estado:** Pendiente · **Prioridad:** Post-MVP (después del piloto) · *por refinar*

**Descripción**
Dejar lista la base de la web de administración, con lo que el piloto muestre que las academias quieren hacer solas.
- **Incluye:** proyecto Angular 22 + PrimeNG 22 + Tailwind CSS v4 ([6.4](../../conventions.md#64-convenciones-del-frontend-angular)), cliente de la API, autenticación, interceptores y errores, contexto de academia y marca, despliegue.

**Criterios de aceptación**
- Un owner inicia sesión en la web, elige academia y ve el panel con su marca.

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| HU-11.01 | Proyecto Angular 22 con PrimeNG 22 y Tailwind CSS v4 | Post-MVP | M | — | Pendiente |
| HU-11.02 | Cliente de la API generado | Post-MVP | S | HU-11.01 | Pendiente |
| HU-11.03 | Autenticación con Supabase en la web | Post-MVP | M | HU-11.01 | Pendiente |
| HU-11.04 | Interceptores y manejo de errores | Post-MVP | S | HU-11.02 | Pendiente |
| HU-11.05 | Contexto de academia y marca | Post-MVP | M | HU-11.03 | Pendiente |
| HU-11.06 | Despliegue de la web | Post-MVP | M | HU-00.08 | Pendiente |

Los criterios iniciales siguen la [sección 6.4](../../conventions.md#64-convenciones-del-frontend-angular) (incluida la llave de licencia `PRIMEUI_LICENSE_KEY`, que nunca entra al repositorio) y las pruebas mínimas de la web en 6.3. Se refinan al llegar a esta épica.
