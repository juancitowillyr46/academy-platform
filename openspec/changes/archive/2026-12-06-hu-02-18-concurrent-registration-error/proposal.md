Historia: [docs/backlog/epic-02-players-guardians/hu-02-18-concurrent-registration-error.md](../../../docs/backlog/epic-02-players-guardians/hu-02-18-concurrent-registration-error.md)

# Proposal: HU-02.18 Corregir el error 500 al registrar el mismo jugador a la vez

## Why

La prueba `The_same_player_at_once` falló una vez en CI con `[Created, InternalServerError]`. Dos registros simultáneos deben terminar siempre en 201 y 409, nunca en 500.

## What Changes

- Primero se reproduce: las dos pruebas de concurrencia pasan a 20 repeticiones seguidas y se registra la excepción del servidor.
- Si la causa es un bloqueo mutuo (`40P01`, hipótesis de la evaluación), `RegisterPlayerHandler` lo reintenta igual que `23505`. Si es otra, se detiene y se consulta al Product Owner antes de corregir.
- Un error de la base que no sea de carrera sigue respondiendo 500 sin datos internos.
- Sin cambios de contrato, tablas ni móvil.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `players`: los registros simultáneos se prueban con 20 repeticiones y nunca responden 500.

## Impact

- Módulo `People`: `RegisterPlayerHandler` (condición del reintento).
- Pruebas: `RegisterPlayerTests` (integración).
