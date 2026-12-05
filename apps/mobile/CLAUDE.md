# CLAUDE.md (apps/mobile)

Reglas propias del móvil. Las reglas generales están en el `CLAUDE.md` de la raíz; el detalle, en 6.5 de `docs/conventions.md`.

## Estructura

- Expo SDK 58 (React Native 0.88, React 19.3), Expo Router, gluestack-ui v5 y NativeWind v5 (ADR 0032). Las dependencias de Expo se agregan con `npx expo install`, no con `pnpm add`.
- `app/`: rutas delgadas que solo montan la pantalla de su feature. `app/_layout.tsx` monta los proveedores y carga Public Sans.
- `src/features/<feature>/` (`screens/`, `components/`, `api.ts`, `hooks/`) y `src/shared/` (`ui/`, `theme/`, y lo que traigan las historias de EP-10). Alias `@/` = `src/`.
- Límites verificados con ESLint (`eslint-plugin-boundaries`): una feature no importa otra; `shared/` no importa features.
- `packages/api-client` y `packages/domain` vienen del workspace de pnpm; Metro los resuelve sin configuración extra.

## Estilos

- Solo los tokens de `global.css` (6.5): colores (`bg-surface`, `text-text-muted`, `bg-primary-soft`…), radios (`rounded-field`, `rounded-block`, `rounded-icon`), tipografía (`text-title`, `font-bold`…) y espacios en base 4 (`p-5` = 20). La paleta de Tailwind está quitada (`bg-red-500` no genera nada); los valores arbitrarios (`bg-[#fff]`, `h-[52px]`) no se usan.
- Claro y oscuro siguen al celular (`@media (prefers-color-scheme: dark)`); nunca forzar el modo.
- `font-*` elige la familia de Public Sans por peso (en Android una fuente propia ignora `fontWeight`).
- `src/shared/ui/`: componentes copiados de las plantillas de NativeWind v5 de gluestack-ui (`apps/starter-kit-expo/components/ui`, rama `main`, commit `13cb44a`) y ajustados al sistema de diseño. No se usa su instalador (clona todo su repositorio). Son código propio: se copian solo los que se usan.

## Versiones fijadas

- `nativewind` 5.0.0-rc.2, `react-native-css` 4.0.0-rc.1 y `lightningcss` 1.30.1 (`overrides` en `pnpm-workspace.yaml`): otra versión de `lightningcss` rompe la compilación del CSS.
- ESLint 9: `eslint-plugin-react` (de `eslint-config-expo`) no funciona con ESLint 10.
- `nativewind-env.d.ts` lo genera Metro y se sube al repositorio.

## Comandos

Desde `apps/mobile`, como en todo el repositorio con `corepack pnpm` (3.7):

```bash
corepack pnpm start       # Expo; en el iPhone, Expo Go con el código QR (misma red Wi-Fi)
corepack pnpm typecheck
corepack pnpm lint
corepack pnpm test
```

`npx expo install` llama a `pnpm` directamente: en esa terminal, `corepack enable --install-directory <carpeta temporal>` y esa carpeta al inicio del PATH, solo para ese comando.
