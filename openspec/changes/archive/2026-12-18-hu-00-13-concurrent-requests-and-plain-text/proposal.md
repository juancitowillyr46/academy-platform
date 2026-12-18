Historia: [docs/backlog/epic-00-api-foundations/hu-00-13-concurrent-requests-and-plain-text.md](../../../docs/backlog/epic-00-api-foundations/hu-00-13-concurrent-requests-and-plain-text.md)

# Proposal: HU-00.13 Responder bien a peticiones simultáneas y a textos inválidos

## Why

Cuando varios guardan a la vez, o llega un carácter nulo, la API responde 500 (medido el 2026-12-18). Además se puede borrar a un jugador con pagos, cuyo recibo muestra sus datos, y corregir un nacimiento a una fecha posterior al ingreso.

## What Changes

- Un solo reintento compartido, con espera al azar y 12 intentos, que confirma solo si el resultado es un éxito. Reemplaza las 11 copias de People, Tenancy y Billing, y lo usa también el cambio de posiciones.
- Una sola regla de texto sin caracteres de control. Reemplaza las 8 copias y se agrega donde falta: nombre de la academia, motivos y notas del pago.
- `DELETE /players/{playerId}` con pagos, aunque estén revertidos: 409 `PLAYER_IN_USE` (antes 204). HU-02.11, criterio 15.
- `PATCH /people/{personId}` con nacimiento posterior al ingreso: 400 `VALIDATION_ERROR` (antes 200). HU-02.10, criterio 11.

Fuera: invitar a un miembro (envía un correo dentro de la transacción), las consultas repetidas y las demás reglas copiadas del diagnóstico.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `api-conventions`: peticiones simultáneas y texto sin caracteres de control.
- `players`: posiciones a la vez, jugador con pagos y nacimiento posterior al ingreso.

## Impact

- `Shared.Infrastructure`: transacción con reintento y regla de texto. Módulos People, Tenancy y Billing; `IPlayerCharges` gana una consulta.
- Sin migración, ni rutas, campos o códigos nuevos. `v1.json` no debería cambiar; se comprueba al cerrar.
- Docs: 6.1 (tabla de patrones y validación) e inventario de pruebas.
- **Delicada** (toca pagos y datos personales): revisión del Product Owner en el PR.
