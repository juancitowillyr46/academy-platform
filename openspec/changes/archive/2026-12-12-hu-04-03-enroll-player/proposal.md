Historia: [docs/backlog/epic-04-concepts-enrollments/hu-04-03-enroll-player.md](../../../docs/backlog/epic-04-concepts-enrollments/hu-04-03-enroll-player.md)


# Proposal: HU-04.03 Inscribir jugador con paquete o conceptos sueltos

## Why

La academia necesita inscribir a un jugador para que se generen sus cobros. Hoy hay conceptos y paquetes, pero nada que cobrar.

## What Changes

- Tres tablas nuevas: `enrollments`, `enrollment_items` y `charges`.
- Tres rutas: inscribir, asignar cobros a una inscripción sin ellos y consultar la inscripción de un jugador.
- Un jugador con cobros no anulados, o un acudiente responsable de alguno, ya no se puede borrar. Sin cobros, el borrado cierra la inscripción.
- Un concepto con ítems vigentes o cobros ya no se borra ni cambia de periodicidad.

## Capabilities

### New Capabilities
- `enrollments`: inscripción, cobros que genera y su consulta.

### Modified Capabilities
- `players`: borrado bloqueado por cobros.
- `billing-concepts`: un concepto cobrado está en uso.

## Impact

- Módulos `Billing` y `People`, que se hablan solo por `Billing.Contracts` y `People.Contracts`.
- Migración `AddEnrollments` con RLS, permisos y un trigger en `charges`.
- `openapi/v1.json` y `packages/api-client` regenerados.
- Docs: 5.4, catálogo de errores (6.2), notas de HU-02.11 y HU-04.01.
- **Delicada** (dinero y permisos): revisión del Product Owner en el PR.
