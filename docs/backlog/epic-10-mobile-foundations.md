# EP-10 — Fundaciones del móvil

**Estado:** Pendiente · **Prioridad:** MVP · Empieza después de EP-01 (necesita `GET /me/tenants`).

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
| HU-10.01 | Proyecto Expo con gluestack-ui v5 y NativeWind v5 | MVP | M | — | Pendiente |
| HU-10.02 | Cliente de la API con TanStack Query | MVP | S | HU-10.01, HU-00.07 | Pendiente |
| HU-10.03 | Autenticación con Supabase en el móvil | MVP | M | HU-10.01 | Pendiente |
| HU-10.04 | Manejo de errores | MVP | S | HU-10.02 | Pendiente |
| HU-10.05 | Contexto de academia y marca | MVP | M | HU-10.03, HU-01.02 | Pendiente |
| HU-10.06 | Builds y distribución del piloto | MVP | M | HU-10.05, HU-00.08 | Pendiente |

## HU-10.01 Proyecto Expo con gluestack-ui v5 y NativeWind v5
MVP · M · Pendiente

**Descripción:** crear el proyecto móvil con su estructura y sistema de estilos, para construir pantallas consistentes desde el inicio.

**Criterios de aceptación**
1. `[M]` Expo SDK 57 con Expo Router, gluestack-ui v5 y NativeWind v5 según [6.5](../conventions.md#65-convenciones-del-móvil-expo--react-native); estructura `app/` + `src/features/` + `src/shared/` ([3.4](../architecture.md#34-estructura-del-proyecto-monorepo)).
2. `[M]` Metro resuelve `packages/api-client` y `packages/domain` del workspace de pnpm.
3. `[V]` Typecheck y lint (con límites de importación) pasan en CI (`mobile.yml`).
4. `[Unit]` La app renderiza el layout raíz con sus proveedores.

## HU-10.02 Cliente de la API con TanStack Query
MVP · S · Pendiente

**Descripción:** llamar a la API con el cliente generado desde el OpenAPI versionado, para no escribir tipos a mano ni duplicar estado.

**Criterios de aceptación**
1. `[Unit]` Cada llamada lleva `Authorization: Bearer` y la ruta `/api/v1/tenants/{tenantId}/...` con la academia activa.
2. `[V]` CI regenera el cliente desde `apps/api/openapi/v1.json` y falla si está desactualizado.

## HU-10.03 Autenticación con Supabase en el móvil
MVP · M · Pendiente

**Descripción:** como usuario, quiero iniciar sesión, registrarme y cerrar sesión desde el celular, para usar la app.

**Criterios de aceptación**
1. `[M]` Login, registro y cierre de sesión funcionan contra Supabase local; la sesión se guarda en SecureStore y se renueva sola.
2. `[Unit]` Sin sesión, las rutas de `(app)` redirigen a `(auth)`.

## HU-10.04 Manejo de errores
MVP · S · Pendiente

**Descripción:** como usuario, quiero mensajes de error claros, para entender qué pasó.

**Criterios de aceptación**
1. `[Unit]` Un Problem Details se traduce al mensaje en español según su `code`; un `code` desconocido muestra un mensaje genérico con el `traceId`.
2. `[Unit]` Los `errors` de validación se asignan a los campos del formulario.
3. `[Unit]` Un 401 cierra la sesión y lleva al login.

## HU-10.05 Contexto de academia y marca
MVP · M · Pendiente

**Descripción:** como usuario, quiero elegir la academia en la que trabajo y que la app la recuerde, para no elegirla cada vez.

**Criterios de aceptación**
1. `[M]` Con una membresía entra directo; con varias, ve el selector; sin membresías, la pantalla "sin academia".
2. `[Unit]` Sin academia elegida, las rutas de `(app)` redirigen a `select-tenant`.
3. `[M]` La academia activa se recuerda (SecureStore), se puede cambiar desde "Más" y aplica su color primario.

## HU-10.06 Builds y distribución del piloto
MVP · M · Pendiente

**Descripción:** como operador, quiero instalar la app en los celulares de la academia piloto y corregirla rápido, para validar sin publicar en las tiendas.

**Criterios de aceptación**
1. `[V]` Expo Build genera el perfil *preview* para Android e iOS.
2. `[M]` Distribución con TestFlight y prueba interna de Google Play; una corrección de JavaScript llega con Expo Update.
3. `[M]` Las variables `EXPO_PUBLIC_*` contienen solo valores públicos.

**Pruebas de EP-10:** 7 `[Unit]`.
