# Proposal: HU-04.02 Crear paquetes de inscripción

Historia: [docs/backlog/epic-04-concepts-enrollments/hu-04-02-manage-enrollment-packages.md](../../../docs/backlog/epic-04-concepts-enrollments/hu-04-02-manage-enrollment-packages.md)

## Why

Agrupar conceptos con precios promocionales permite inscribir más rápido.

## What Changes

- Tablas `enrollment_packages` y `package_items` con RLS y migración.
- API: listar (con ítems y `available`), crear, cambiar y borrar paquetes.
- Conceptos: `CONCEPT_IN_USE` al borrar o cambiar la periodicidad de uno incluido en un paquete (HU-04.01, criterios 3 y 4).
- Móvil: bocetos 23b, 23d, 23e y 23f.
- Fuera: inscribir (HU-04.03).

## Capabilities

### New Capabilities
- `enrollment-packages`: paquetes de conceptos por academia.

### Modified Capabilities
- `mobile-billing`: pestaña de paquetes (capacidad que crea HU-04.01).

## Impact

- `Modules/Billing`, dos políticas en `database/policies/`, migración, `openapi/v1.json`, `packages/api-client`.
- `apps/mobile/src/features/billing`.
- Docs: 5.2 (permiso `DELETE` en `package_items`).
- **Delicada** (dinero, permisos, aislamiento): revisión del Product Owner en el PR.
