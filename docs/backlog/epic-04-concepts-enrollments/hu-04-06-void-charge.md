# HU-04.06 Anular un cobro
MVP · S · Depende de: HU-04.04

Épica: [EP-04](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner o admin, quiero anular un cobro mal creado, para que deje de aparecer como deuda.

**Criterios de aceptación**
1. `[Int]` Dado un cobro sin abonos y un motivo, cuando lo anulo, entonces queda VOID con su motivo; no se borra.
2. `[Int]` Dado un cobro con abonos, entonces responde 409 `CHARGE_HAS_PAYMENTS`.
3. `[Int]` Dado un STAFF, entonces responde 403 `INSUFFICIENT_ROLE`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/charges/{chargeId}/void` → 200
- Petición: `{ reason }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 409 `CHARGE_HAS_PAYMENTS`

**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `CHARGE_HAS_PAYMENTS`.
