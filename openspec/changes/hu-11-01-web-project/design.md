## Verificado y no verificado (2026-12-15)

| Dato | Estado |
|---|---|
| Sakai `master` (commit `96d7149`): Angular 21, TypeScript 5.9, PrimeNG 21, Karma/Jasmine, sin ninguna prueba | Verificado |
| Sakai tal cual instala con `npm ci`, compila y levanta (Angular 21.0.6, PrimeNG 21.0.2); un aviso de presupuesto (1,75 MB sobre 1 MB, con las demos) | Verificado |
| `src/assets` de Sakai es el submódulo `cetincakiroglu/sakai-assets`, **sin archivo de licencia** | Verificado |
| `primeng` 21 (hasta 21.1.10), `@primeuix/themes` 2 y `primeicons` 7 son MIT y no piden llave | Verificado |
| `eslint.config.js` de Sakai está en el formato antiguo y no declara `angular-eslint`: **el lint se monta desde cero** | Verificado |
| `@angular/build` 21 usa `vite` 7, que admite `lightningcss ^1.21.0`; el workspace fuerza 1.30.1 | Verificado; no probado con pnpm |

## Paso 1: Sakai sin cambios (hecho)

`apps/web` tiene hoy una copia de Sakai `96d7149`, **sin versionar**, que compila y levanta. No se actualiza ninguna versión (ADR 0037).

**Nada de esa copia se sube tal cual:** incluye `src/assets` (sin licencia) y `public/demo`. Se recorta en el paso 2 antes del primer commit.

Versiones permitidas: Angular `^21`, TypeScript `~5.9`, `primeng` `^21`, `@primeuix/themes` `^2`, `primeicons` `^7`, `angular-eslint` `^21`. Las versiones mayores siguientes de PrimeNG y sus paquetes piden llave.

## Relación con Sakai

`apps/web` es código nuestro que parte del commit `96d71496d685b5c110efd2875abaa2bf89a56ad2` de Sakai; su historial no entra en el repositorio. Para ver qué cambió después (el remoto es configuración local, cada clon lo agrega):

```bash
git remote add sakai https://github.com/primefaces/sakai-ng.git
git remote set-url --push sakai DISABLED
git fetch --no-tags sakai
git diff 96d7149 sakai/master -- src angular.json package.json
```

Los cambios útiles se copian a mano, sin subir de versión mayor (ADR 0037). Ese commit base se anota en `apps/web/CLAUDE.md` y se actualiza cuando se traigan cambios.

## Paso 2: llevar a `apps/web` solo lo que sirve

- **Sí:** configuración de Angular y TypeScript, `main.ts`, `index.html`, componente raíz, `app.config.ts`, rutas, `LICENSE.md` de Sakai (como `apps/web/LICENSE.sakai.md`).
- **No:** `pages/`, `public/demo/`, `chart.js`, `quill`, `primeclt`, Karma/Jasmine, `vercel.json`, `package-lock.json`, **el submódulo `src/assets`** ni el `layout/` de Sakai.

**Decisión para el Product Owner:** no copiar los estilos de `sakai-assets`. No tienen licencia declarada en un repositorio público nuestro, y la historia ya pide un menú propio; se escribe con Tailwind según W6. El criterio 1 se sigue cumpliendo (configuración y estructura de Sakai, con su aviso).

## Estructura

```
apps/web/
  CLAUDE.md, LICENSE.sakai.md, package.json (@academy-platform/web)
  proxy.conf.json
  src/app/            app.component.ts, app.config.ts, app.routes.ts
  src/features/       vacío hasta HU-11.03
  src/shared/layout/  shell y menú lateral
  src/shared/ui/theme/academias-preset.ts
```

Reglas de [6.4](../../../docs/conventions.md#64-convenciones-del-frontend-angular): standalone, sin zone.js, `OnPush`, signals; una feature no importa otra; `shared/` no importa features (`eslint-plugin-boundaries`, como en `apps/mobile`).

## Menú (W6 · A)

- Abierto 248 px, cerrado 76 px. Fondo blanco, borde derecho `#E3E7E5`, texto `#17201B`, activo sobre `#EEF2FF` en `#1D4ED8`.
- Arriba: insignia «PT», «PlayerTech» y botón «Cerrar el menú» / «Abrir el menú» (`aria-label`).
- Una opción: «Academias». Cerrado, su nombre sale al pasar el cursor y al enfocarla con el teclado (`pTooltip`).
- El bloque inferior (iniciales, correo y «Salir») lo agrega HU-11.03: aquí no hay sesión y no se ponen datos de ejemplo.
- Iconos: los SVG del boceto. Fuente Public Sans servida por la web (`@fontsource/public-sans`), no desde Google.
- Solo modo claro. Preset propio sobre Aura con primario `#1D4ED8`.

## Proxy, pruebas y CI

- `proxy.conf.json`: `"/api" → http://localhost:5080`. La API no cambia.
- Pruebas con Vitest (`@angular/build:unit-test`). Esta historia no tiene `[Unit]`: si el ejecutor falla sin ninguna prueba, dejar la prueba mínima que genera Angular y anotarla en `test-inventory.md`.
- `web.yml`: como [mobile.yml](../../../.github/workflows/mobile.yml) (Node 24, `corepack pnpm install --frozen-lockfile --filter "@academy-platform/web..."`), luego lint, build y test.

## `lightningcss`

`pnpm-workspace.yaml` fuerza `lightningcss: 1.30.1` porque NativeWind del móvil se rompe con 1.30.2 o superior. Ese `override` también alcanza a `vite` de Angular, que en la versión 7 lo admite: **no se toca**. Después de agregar la web comprobar que compila con pnpm y que `typecheck` y `test` del móvil pasan.

## Probar en local

`corepack pnpm db:start`; API: `dotnet run --project apps/api/src/Hosts/AcademyPlatform.Api` (puerto 5080); web: `corepack pnpm --filter @academy-platform/web start` (puerto 4200).
