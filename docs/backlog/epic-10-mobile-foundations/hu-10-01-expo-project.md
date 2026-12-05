# HU-10.01 Proyecto Expo con gluestack-ui v5 y NativeWind v5
MVP · M

Épica: [EP-10](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-10-01-expo-project

**Descripción:** crear el proyecto móvil con su estructura y sistema de estilos, para construir pantallas consistentes desde el inicio.

**Criterios de aceptación**
1. `[M]` Expo SDK 58 con Expo Router, gluestack-ui v5 y NativeWind v5 según [6.5](../../conventions.md#65-convenciones-del-móvil-expo--react-native); estructura `app/` + `src/features/` + `src/shared/` ([3.4](../../architecture.md#34-estructura-del-proyecto-monorepo)).
2. `[M]` Metro resuelve `packages/api-client` y `packages/domain` del workspace de pnpm. Esta historia los crea vacíos; HU-10.02 genera el cliente y HU-10.04 agrega los mensajes de error.
3. `[V]` Typecheck y lint (con límites de importación) pasan en CI (`mobile.yml`).
4. `[Unit]` La app renderiza el layout raíz con sus proveedores.
5. `[M]` El tema define los tokens del estilo flat de [6.5](../../conventions.md#65-convenciones-del-móvil-expo--react-native) (colores en claro y oscuro, tipografía Public Sans, espacios y radios), con el azul `#1D4ED8` como primario por defecto; las pantallas usan solo esos tokens, nunca colores ni tamaños fijos.
