# Proposal: HU-04.01 Configurar conceptos de cobro

Historia: [docs/backlog/epic-04-concepts-enrollments/hu-04-01-manage-billing-concepts.md](../../../docs/backlog/epic-04-concepts-enrollments/hu-04-01-manage-billing-concepts.md)

## Why

La academia necesita definir lo que cobra antes de armar paquetes e inscribir.

## What Changes

- Tabla `billing_concepts` con RLS y migración.
- API: listar, crear, cambiar y borrar conceptos (primeras funciones del módulo `Billing`).
- Móvil: «Conceptos y paquetes» en «Academia», pestaña de conceptos (bocetos 23, 23b y 23c).
- Fuera: paquetes (HU-04.02) y el rechazo por cobros (llega con `charges`).

## Capabilities

### New Capabilities
- `billing-concepts`: catálogo de conceptos de cobro por academia.
- `mobile-billing`: configuración de cobros en el móvil.

### Modified Capabilities
(ninguna)

## Impact

- `Modules/Billing`, `database/policies/billing_concepts.sql`, migración, `openapi/v1.json`, `packages/api-client`.
- `apps/mobile`: `features/billing`, rutas bajo `academy/`, `academy-screen`.
- Docs: 6.2 (`CONCEPT_IN_USE`).
- **Delicada** (dinero, permisos, aislamiento): revisión del Product Owner en el PR.
