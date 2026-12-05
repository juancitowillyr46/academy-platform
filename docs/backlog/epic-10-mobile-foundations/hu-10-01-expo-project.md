# HU-10.01 Proyecto Expo con gluestack-ui v5 y NativeWind v5
MVP · M

Épica: [EP-10](README.md) · Estado: ver la tabla de la épica

**Descripción:** crear el proyecto móvil con su estructura y sistema de estilos, para construir pantallas consistentes desde el inicio.

**Criterios de aceptación**
1. `[M]` Expo SDK 57 con Expo Router, gluestack-ui v5 y NativeWind v5 según [6.5](../../conventions.md#65-convenciones-del-móvil-expo--react-native); estructura `app/` + `src/features/` + `src/shared/` ([3.4](../../architecture.md#34-estructura-del-proyecto-monorepo)).
2. `[M]` Metro resuelve `packages/api-client` y `packages/domain` del workspace de pnpm.
3. `[V]` Typecheck y lint (con límites de importación) pasan en CI (`mobile.yml`).
4. `[Unit]` La app renderiza el layout raíz con sus proveedores.
5. `[M]` El tema define los tokens del estilo flat de [6.5](../../conventions.md#65-convenciones-del-móvil-expo--react-native) (primario, `surface`, textos, rojo y ámbar de estado), con el azul `#1D4ED8` como primario por defecto; las pantallas usan solo esos tokens, nunca colores fijos.
