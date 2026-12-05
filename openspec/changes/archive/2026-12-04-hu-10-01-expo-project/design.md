## Context

- **Probado antes de proponer** (prueba rápida en una carpeta temporal, ya borrada): Expo SDK 58 (React Native 0.88.1, React 19.3), NativeWind 5.0.0-rc.2 y el proveedor y el botón de gluestack-ui v5. Generan el bundle de Android con los colores del tema, y pasan typecheck y un test de Jest del layout raíz. Metro resolvió un paquete del workspace de pnpm sin configuración extra.
- **Sin comprobar:** la app en un celular o emulador, el lint con límites de importación y el flujo de CI.
- **Sin contrato:** la historia no expone ni consume endpoints.

## Goals / Non-Goals

**Goals:** proyecto, tema, layout raíz, paquetes vacíos, lint y CI.

**Non-Goals:** pantallas de negocio, cliente de la API, sesión, errores, marca por academia, builds.

## Decisions

- **Versiones fijadas (ADR 0032):** `nativewind` 5.0.0-rc.2, `react-native-css` 4.0.0-rc.1 y `lightningcss` 1.30.1 (por `overrides` en `pnpm-workspace.yaml`). Con 1.33 la compilación del CSS falla, y la 1.30.2 la rechaza la propia librería. Las demás dependencias de Expo se instalan con `expo install`.
- **gluestack-ui sin su instalador:** el instalador clona todo el repositorio de gluestack-ui y en la prueba se colgó. Se copian a `src/shared/ui/` las plantillas de NativeWind v5 (`apps/starter-kit-expo/components/ui` en la rama `main`), solo las que se usan: `gluestack-ui-provider`, `button` y `text`. Se anota de dónde salen en `apps/mobile/CLAUDE.md`.
- **Tokens en `global.css`:** variables en `:root` para claro y `@media (prefers-color-scheme: dark)` para oscuro (el modo sigue al celular). `@theme` las expone como utilidades: `bg-surface`, `text-text-muted`, `bg-primary-soft`, `rounded-field` (14), `rounded-block` (18), `rounded-icon` (8), `text-title` (26/800), etc. Los espacios usan la escala de Tailwind (base 4: `p-5` = 20). `primary-soft` se guarda como hex ya calculado (13 % y 22 % sobre el fondo). HU-10.05 cambiará `primary` en tiempo de ejecución.
- **Fuente:** Public Sans con `@expo-google-fonts/public-sans` (pesos 400 a 800), cargada en el layout raíz antes de mostrar las rutas.
- **Paquetes vacíos:** `@academy-platform/api-client` y `@academy-platform/domain`, cada uno con `package.json` (`main: src/index.ts`) y un `index.ts` que exporta solo su nombre. La pantalla inicial no los muestra (6.5: nada sin API); el criterio 2 se revisa con un bundle que los importa.
- **Límites de importación:** ESLint (flat config) con `eslint-config-expo` y `eslint-plugin-boundaries`. Tipos de elemento: `app`, `feature` (por carpeta) y `shared`. Una feature no importa otra; `shared` no importa features; `app` importa ambas.
- **Jest:** preset `jest-expo`; se extienden sus `transformIgnorePatterns` con `@gluestack-ui`, `nativewind` y `react-native-css`; `[.]css$` se simula. Testing Library v14 (render con `await`).
- **pnpm 12:** `allowBuilds` deja sin ejecutar el script de `@parcel/watcher`; sin esa regla, pnpm se niega a instalar.
- **CI:** `mobile.yml` solo cuando cambian `apps/mobile/**`, `packages/**`, `pnpm-*` o el propio flujo. No es un check obligatorio (con filtros de ruta no puede serlo).

## Archivos

- `pnpm-workspace.yaml` (`packages`, `overrides`, `allowBuilds`), `package.json` raíz (descripción) y `pnpm-lock.yaml`.
- `apps/mobile/`:
  - configuración: `package.json`, `app.config.ts`, `metro.config.js`, `postcss.config.mjs`, `global.css`, `tsconfig.json`, `eslint.config.js`, `jest.config.js`, `nativewind-env.d.ts`, `CLAUDE.md`;
  - rutas: `app/_layout.tsx` y `app/index.tsx`;
  - `src/shared/theme/`, `src/shared/ui/` (provider, button, text) y `src/features/home/screens/`;
  - prueba: `__tests__/root-layout.test.tsx`.
- `packages/api-client/` y `packages/domain/`.
- `.github/workflows/mobile.yml`.

## Migration Plan

Sin migraciones.

## Risks / Trade-offs

- [NativeWind v5 en versión candidata puede cambiar] → versión exacta fijada; se sube a la estable en una historia propia.
- [Plantillas de gluestack copiadas a mano pueden quedar atrás] → son código propio desde ese momento, como pide 6.5.
- [`mobile.yml` no es obligatorio en `main`] → se revisa en verde en cada PR que toque el móvil.
- [El PNG del diagrama del móvil sigue diciendo SDK 57] → no hay herramienta para regenerarlo; el SVG ya está corregido.
