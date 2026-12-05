Historia: docs/backlog/epic-10-mobile-foundations/hu-10-01-expo-project.md

## Why

HU-10.01 Proyecto Expo con gluestack-ui v5 y NativeWind v5: crear la app móvil con su estructura y su sistema de estilos, para que cada historia de pantallas parta de una base consistente.

## What Changes

- `apps/mobile` nuevo: Expo SDK 58, Expo Router, gluestack-ui v5 copiado en `src/shared/ui/` y NativeWind v5 en versión candidata fijada (ADR 0032).
- Tema con los tokens de 6.5: colores en claro y oscuro (azul `#1D4ED8` por defecto), Public Sans, espacios y radios.
- `packages/api-client` y `packages/domain` vacíos en el workspace de pnpm; Metro los resuelve.
- Lint con límites de importación y el flujo de CI `mobile.yml` (typecheck, lint, tests).
- Fuera de alcance: pantallas, cliente de la API (HU-10.02), sesión (HU-10.03), errores (HU-10.04), marca de la academia (HU-10.05), builds (HU-10.06).

## Capabilities

### New Capabilities

- `mobile-app`: estructura, tema y layout raíz de la app móvil.

### Modified Capabilities

- `ci-pipeline`: CI del móvil.

## Impact

- Nuevo: `apps/mobile/`, `packages/api-client/`, `packages/domain/`, `.github/workflows/mobile.yml`.
- Raíz: `pnpm-workspace.yaml` (paquetes, versiones fijadas, scripts de instalación permitidos) y `package.json`.
- Docs: ya corregidos antes de proponer (ADR 0032, 3.1, 3.4, 6.5, v0.32); al cerrar, 3.4 si la estructura real difiere y 3.7 con los comandos del móvil.
- Sin cambios en la API, la base ni el contrato.
