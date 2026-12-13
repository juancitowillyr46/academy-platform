Historia: [docs/backlog/epic-04-concepts-enrollments/hu-04-09-remove-enrollment-charges.md](../../../docs/backlog/epic-04-concepts-enrollments/hu-04-09-remove-enrollment-charges.md)


# Proposal: HU-04.09 Quitar los cobros de una inscripción

## Why

Una inscripción puede quedar con el paquete equivocado. Los cobros no se borran: hay que anularlos para asignar los correctos.

## What Changes

- `POST /enrollments/{enrollmentId}/charges/void`: anula los cobros de la inscripción y sus ítems; el jugador sigue inscrito.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `enrollments`: quitar cobros.

## Impact

- Módulo `Billing`, slice `RemoveCharges`. Sin tablas ni migración (usa las de HU-04.03).
- `openapi/v1.json` y `packages/api-client` regenerados.
- Docs: catálogo de errores (6.2).
- **Delicada** (dinero y permisos): revisión del Product Owner en el PR.
