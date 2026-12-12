# Design: HU-04.01 Configurar conceptos de cobro

## Context

- Verificado: `Billing` solo tiene `AddBilling` y `MapBillingEndpoints` vacíos; no hay tablas de cobros.
- Verificado: ya existen el filtro `SoftDelete`, los roles por endpoint y el patrón de RLS con `has_role`.
- Sin verificar: nada se ejecutó contra la base para esta propuesta.

## Contract

Base `/api/v1/tenants/{tenantId}/billing-concepts`. Concepto: `{ id, code, name, category, billingPeriod, defaultPrice, isActive }`.

| Ruta | Roles | Petición | Respuesta | Errores |
|---|---|---|---|---|
| `GET ?page&pageSize` | OWNER, ADMIN, STAFF | — | 200 lista paginada por nombre | 400, 403 |
| `POST` | OWNER, ADMIN | `{ name, category, billingPeriod, defaultPrice, isActive? }` | 201 | 400, 403 |
| `PATCH /{conceptId}` | OWNER, ADMIN | los mismos campos, todos opcionales | 200 | 400, 403, 404, 409 `CONCEPT_IN_USE` |
| `DELETE /{conceptId}` | OWNER, ADMIN | — | 204 | 403, 404, 409 `CONCEPT_IN_USE` |

`category`: `MONTHLY_FEE`, `ENROLLMENT_FEE`, `UNIFORM`, `TOURNAMENT`, `OTHER`. `billingPeriod`: `MONTHLY`, `ONCE`. `defaultPrice` en pesos enteros (≥ 0, hasta 10 dígitos, sin centavos), para que cobros y pagos cuadren. Nombre obligatorio, hasta 100 caracteres.

## Decisions

- Código: nombre sin tildes, en mayúsculas, con `_` en lugar de otros caracteres; si existe, `_2`, `_3`… No cambia al renombrar. Índice único parcial `(tenant_id, code) where deleted_at is null`; ante `23505` se reintenta.
- Un slice por ruta en `Billing/Features/`; entidad y configuración en `Billing/Persistence/`.
- RLS: `select`, `insert` y `update` para OWNER, ADMIN (STAFF solo `select`); `app_api` sin `DELETE`.
- El rechazo por paquete (criterios 3 y 4) necesita `package_items`: sus pruebas y su código entran con HU-04.02, en el mismo flujo.

## Migration

Una migración crea `billing_concepts` (checks de las dos listas y del precio, única `(tenant_id, id)` para las claves compuestas) y aplica su política. No toca datos existentes.

## Risks / Trade-offs

- [Dos altas a la vez con el mismo nombre] → índice único y reintento.
- [Los criterios 3 y 4 quedan pendientes hasta HU-04.02] → la historia no se marca como Hecha antes.
