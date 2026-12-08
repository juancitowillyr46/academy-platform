# Proposal: HU-02.18 Reintentar el registro ante un bloqueo mutuo

Historia: [docs/backlog/epic-02-players-guardians/hu-02-18-concurrent-registration-error.md](../../../docs/backlog/epic-02-players-guardians/hu-02-18-concurrent-registration-error.md)

## Why

Dos registros simultáneos del mismo jugador pueden bloquearse entre sí en la base (`40P01`) y uno recibe un 500. La CI lo reprodujo el 2026-12-07.

## What Changes

- `RegisterPlayer` reintenta ante `23505` y también ante `40P01`, mirando la excepción de origen. El máximo sigue en 5 intentos.
- Sin cambios de contrato, tablas, políticas ni migración.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `players`: el registro sobrevive a un bloqueo mutuo.

## Impact

- `People/Features/RegisterPlayer/RegisterPlayerHandler.cs` y sus pruebas de integración.
- Datos de menores: revisión del Product Owner en el PR.
