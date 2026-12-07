Historia: [docs/backlog/epic-02-players-guardians/hu-02-21-register-consent-from-player-file.md](../../../docs/backlog/epic-02-players-guardians/hu-02-21-register-consent-from-player-file.md)

# Proposal: HU-02.21 Registrar la autorización de datos desde la ficha

## Why

El inicio avisa cuántos jugadores no tienen autorización de datos, pero no hay dónde registrarla desde el celular. Ponerse al día con una familia exige ver en la ficha si falta y registrarla ahí mismo.

## What Changes

- **API:** `GET /players/{playerId}` agrega `hasActiveConsent`, en `null` para VIEWER. `POST /consents` (HU-02.02) no cambia.
- **`packages/domain`:** la versión fija de la política, «1.0».
- **Móvil:**
  - «Autorización de datos: Sí/No» en «Datos del jugador», sin aviso rojo;
  - un ícono abre la hoja 5b con:
    - «Quién la da»: los acudientes del jugador, con el principal elegido;
    - «Cómo la dio»: pastillas «Firmó en papel» y «Por WhatsApp»;
  - «Registrar autorización» guarda y la ficha muestra «Sí» con el aviso «Autorización registrada»;
  - un error se muestra en la hoja y deja reintentar.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `players`: la ficha trae si el jugador tiene autorización vigente.
- `mobile-players`: ver y registrar la autorización desde la ficha.

## Impact

- **Módulo `People`:** `GetPlayer`.
- **Contrato:** `openapi/v1.json` y `packages/api-client` regenerados.
- **`packages/domain`:** constante `DATA_POLICY_VERSION`.
- **Móvil:** la ficha, `consent-sheet` y la mutación `useRegisterConsent`.
- **Documentación:** `open-questions.md` sección 9.
- **Delicada** (autorización de datos de menores): revisión del Product Owner en el PR.
