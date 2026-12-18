[HU-02.25](../../../docs/backlog/epic-02-players-guardians/hu-02-25-player-document-check.md)
# HU-02.25 — Documento de jugador al escribir

## Why
Evitar completar una inscripción repetida y unificar los avisos de documento y celular. Diseño aprobado por el PO el 2026-12-17; implementación autorizada en esta solicitud.

## What Changes
- Consulta mínima de documentos de jugadores y mensaje específico al inscribir.
- Avisos ámbar compartidos y consulta con espera de 400 ms en inscripción y edición.

## Capabilities
### Modified Capabilities
- `players`: disponibilidad por documento, roles y aislamiento.
- `mobile-players`: consulta al escribir y tarjeta común de dato repetido.

## Impact
People, móvil, OpenAPI y api-client; sin tablas ni migración. README de EP-02 y catálogo 6.2. Datos de menores: historia delicada; revisión de aislamiento de ocho puntos antes de entrega.
