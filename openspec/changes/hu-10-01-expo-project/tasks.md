## 1. Pruebas primero

- [x] 1.1 `[Unit]` Layout raíz: falla antes del código y pasa después

## 2. Código

- [x] 2.1 Workspace de pnpm: `packages`, `overrides`, `allowBuilds`, y los paquetes vacíos `api-client` y `domain`
- [x] 2.2 Proyecto Expo SDK 58 con Expo Router, NativeWind v5 fijado y Jest; pasa 1.1
- [x] 2.3 Tema en `global.css` y `src/shared/theme/`, Public Sans, plantillas de gluestack en `src/shared/ui/` y pantalla inicial solo con tokens
- [x] 2.4 ESLint con límites de importación; comprobar que una importación prohibida falla y quitarla
- [x] 2.5 `mobile.yml` (typecheck, lint, tests) y `apps/mobile/CLAUDE.md`

## 3. Cierre

- [x] 3.1 `[M]` Bundle de Android que importa los dos paquetes; app abierta en un emulador o celular, en claro y oscuro (vista por el Product Owner; el modo oscuro solo se comprobó en el bundle, no en el iPhone)
- [x] 3.2 Aplicar los impactos en `docs/` (3.4 si cambió la estructura, 3.7 con los comandos del móvil): revisar el diff
- [x] 3.3 Marcar HU-10.01 como Hecha; nota en `iterations.md`
- [ ] 3.4 `openspec validate --strict`; typecheck, lint y tests en verde; CI `mobile.yml` en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
