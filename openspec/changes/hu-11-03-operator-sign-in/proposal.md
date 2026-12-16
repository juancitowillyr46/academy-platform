Historia: [docs/backlog/epic-11-web-foundations/hu-11-03-operator-sign-in.md](../../../docs/backlog/epic-11-web-foundations/hu-11-03-operator-sign-in.md)

# Proposal: HU-11.03 Entrar como operador

## Antes de empezar

| | |
|---|---|
| Quién la programa | **Codex** |
| Rama | `hu-11-03-operator-sign-in` |
| Depende de | HU-11.04 y **HU-01.14 (API, de Claude) fusionadas** |
| Siguiente | HU-11.07 |
| Leer | [4.3](../../../docs/security.md#43-usuarios-tenants-y-membresías), [6.4](../../../docs/conventions.md#64-convenciones-del-frontend-angular), `apps/web/CLAUDE.md`, diseño de HU-11.04 (`Session`, interceptores) |
| Bocetos | [W1 · Entrar](wireframes/W1-entrar.html) y [W5 · Estados y avisos](wireframes/W5-estados-y-avisos.html) (las dos primeras cajas) |

## Why

El panel es solo para operadores: hay que entrar con correo y contraseña y dejar fuera a cualquier otra cuenta.

## What Changes

- Pantalla de entrada (W1), sesión de Supabase en `sessionStorage`, «Salir» y protección de las rutas del panel.
- Bloque inferior del menú: iniciales, correo y «Salir».

## Capabilities

### New Capabilities
- `web-authentication`: entrada y sesión del operador en la web.

## Impact

- `apps/web`: `features/sign-in/`, `shared/auth/`, rutas y menú. Dependencia `@supabase/supabase-js`.
- Documentación: [4.3](../../../docs/security.md#43-usuarios-tenants-y-membresías) (sesión del operador en la web).
- Queda pendiente el segundo factor antes de usar datos reales ([pendientes](../../../docs/open-questions.md)).
- **Delicada (autenticación y permisos):** el Product Owner revisa el PR.
