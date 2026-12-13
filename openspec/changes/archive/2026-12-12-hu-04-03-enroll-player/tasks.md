## 1. Pruebas primero

- [x] 1.1 `[Unit]` precios, promoción, cantidad, periodo y vencimiento
- [x] 1.2 `[Int]` inscribir: paquete, sueltos, sin cobros, $0, límites, no activo, no disponible
- [x] 1.3 `[Int]` asignar después, duplicado en serie y en paralelo, precios copiados, cambio de principal
- [x] 1.4 `[Int]` consulta, roles, aislamiento de la API y de la base, `guard_charge`
- [x] 1.5 `[Int]` borrado de jugador y acudiente, y concepto en uso
- [x] 1.6 `docs/test-inventory.md` al día con cada prueba

## 2. Código

- [x] 2.1 Entidades, migración `AddEnrollments`, políticas, permisos y trigger
- [x] 2.2 Reglas de precio en `Billing/Domain`
- [x] 2.3 Puertos en `People.Contracts` y `Billing.Contracts` con sus adaptadores
- [x] 2.4 Slices `EnrollPlayer`, `AssignCharges`, `GetEnrollment`
- [x] 2.5 `DeletePlayer`, `DeleteGuardian` y `ConceptUse`

## 3. Cierre

- [x] 3.1 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`
- [x] 3.2 Docs 5.4, 6.2, HU-02.11 y HU-04.01; marcar Hecha
- [x] 3.3 Revisión de aislamiento (8 puntos) y `openspec validate --strict`
