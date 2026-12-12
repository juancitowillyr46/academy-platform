# Design: HU-04.02 Crear paquetes de inscripción

## Context

- Depende de `billing_concepts` (HU-04.01, mismo flujo).
- Verificado: 5.2 clasifica `package_items` como relación pura (borrado físico auditado).

## Contract

Base `/api/v1/tenants/{tenantId}/enrollment-packages`. Paquete: `{ id, name, description, validFrom, validTo, isActive, items: [{ conceptId, conceptName, billingPeriod, price, listPrice, promoMonths, quantity }] }`.

| Ruta | Roles | Petición | Respuesta | Errores |
|---|---|---|---|---|
| `GET ?available&page&pageSize` | OWNER, ADMIN, STAFF | — | 200 lista paginada | 400, 403 |
| `POST` | OWNER, ADMIN | `{ name, description?, validFrom?, validTo?, isActive?, items }` | 201 | 400, 403 |
| `PATCH /{packageId}` | OWNER, ADMIN | solo `{ isActive }`, o el paquete completo | 200 | 400, 403, 404 |
| `DELETE /{packageId}` | OWNER, ADMIN | — | 204 | 403, 404 |

Reglas (400 `VALIDATION_ERROR`): nombre obligatorio; `validTo` ≥ `validFrom`; al menos un ítem; sin conceptos repetidos; concepto existente de la academia; `price` ≥ 0 y sin centavos; `quantity` ≥ 1 (1 si no llega); `promoMonths` ≥ 1, solo en conceptos mensuales y con `price`.

## Decisions

- `PATCH` completo reemplaza datos e ítems: así se puede vaciar una fecha o un precio sin distinguir «ausente» de `null`. `{ isActive }` solo, para activar o desactivar.
- `available=true`: activo, hoy (zona de la academia) dentro de la vigencia, extremos incluidos y vacíos sin límite, y todos sus conceptos activos.
- Guardar un paquete y borrar o cambiar un concepto usan transacción serializable con reintento (patrón de `DeletePlayer`), para que no se crucen.
- Al borrar un paquete sus ítems se conservan; no cuentan para `CONCEPT_IN_USE`.
- RLS: como `billing_concepts`; `package_items` además `delete` para OWNER y ADMIN. Claves foráneas compuestas con `tenant_id`.

## Migration

Crea las dos tablas, sus checks, claves y políticas. No toca datos existentes.

## Risks / Trade-offs

- [Ítem con un concepto de otra academia] → filtro, clave compuesta y prueba.
- [Concepto borrado mientras se guarda un paquete] → transacción serializable.
