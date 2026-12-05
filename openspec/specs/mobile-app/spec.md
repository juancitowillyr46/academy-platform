# mobile-app Specification

## Purpose

Base de la app móvil: proyecto Expo con su estructura, los paquetes compartidos del workspace, el layout raíz y el tema del sistema de diseño (HU-10.01).

## Requirements

### Requirement: The mobile project follows the agreed stack and structure
La app móvil SHALL usar Expo SDK 58 con Expo Router, gluestack-ui v5 y NativeWind v5 según 6.5, con rutas delgadas en `app/` y la lógica en `src/features/` y `src/shared/`.

#### Scenario: [M] Stack y estructura
- **WHEN** se revisa `apps/mobile` en el PR
- **THEN** `package.json` fija esas versiones, los componentes de gluestack están en `src/shared/ui/` y existen `app/`, `src/features/` y `src/shared/`

### Requirement: Metro resolves the shared workspace packages
Metro SHALL resolver `packages/api-client` y `packages/domain` desde el workspace de pnpm.

#### Scenario: [M] Paquetes del workspace
- **WHEN** la app importa un valor de cada paquete y se genera el bundle de Android
- **THEN** el bundle se genera sin errores y contiene esos valores

### Requirement: The root layout renders with its providers
El layout raíz SHALL montar sus proveedores (gluestack, tema y fuente) y mostrar la ruta inicial.

#### Scenario: [Unit] Layout raíz
- **WHEN** se renderiza el router con el layout raíz y la pantalla inicial
- **THEN** la pantalla inicial aparece dentro de los proveedores

### Requirement: Screens use only theme tokens
El tema SHALL definir los tokens de 6.5 (colores en claro y oscuro, Public Sans, espacios y radios), con `#1D4ED8` como primario por defecto, y las pantallas SHALL usar solo esos tokens.

#### Scenario: [M] Tokens del tema
- **WHEN** se revisan el tema y las pantallas en el PR
- **THEN** los valores coinciden con 6.5 y ninguna pantalla tiene colores ni tamaños escritos a mano
