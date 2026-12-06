# EP-10 — Fundaciones del móvil

**Estado:** En curso · **Prioridad:** MVP · Empieza después de EP-01 (necesita `GET /me/tenants`).

**Descripción**
Dejar lista la base de la app móvil para que cada historia de operación tenga su pantalla.
- **Incluye:** proyecto Expo, cliente de la API, autenticación, errores, contexto de academia, builds del piloto.
- **No incluye:** pantallas de negocio (van con cada épica).

**Criterios de aceptación**
- En un celular de prueba, el usuario inicia sesión, elige academia y ve el inicio con la marca de la academia.
- Un error de la API se muestra con un mensaje claro en español.

**Contrato de la épica:** consume `GET /api/v1/me/tenants` (HU-01.02); no expone endpoints.

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| [HU-10.01](hu-10-01-expo-project.md) | Proyecto Expo con gluestack-ui v5 y NativeWind v5 | MVP | M | — | Hecha |
| [HU-10.02](hu-10-02-mobile-api-client.md) | Cliente de la API con TanStack Query | MVP | S | HU-10.01, HU-00.07 | Hecha |
| [HU-10.03](hu-10-03-mobile-authentication.md) | Autenticación con Supabase en el móvil | MVP | M | HU-10.01, HU-10.04 | Hecha |
| [HU-10.04](hu-10-04-mobile-error-handling.md) | Manejo de errores | MVP | S | HU-10.02 | Hecha |
| [HU-10.05](hu-10-05-mobile-tenant-context-and-branding.md) | Contexto de academia y marca | MVP | M | HU-10.03, HU-01.02 | Hecha |
| [HU-10.06](hu-10-06-mobile-pilot-builds.md) | Builds y distribución del piloto | MVP | M | HU-10.05, HU-00.08 | Pendiente |
| [HU-10.07](hu-10-07-mobile-accept-invitation.md) | Aceptar una invitación desde el móvil | MVP | M | HU-10.03, HU-01.04, HU-01.12 | Descartada (la reemplaza HU-01.13) |
| [HU-10.08](hu-10-08-mobile-password-recovery.md) | Recuperar la clave desde el móvil | MVP | S | HU-10.03 | Pendiente |

Cada historia con criterios tiene su archivo en esta carpeta (enlazado en la tabla). El estado vive solo en esta tabla.
