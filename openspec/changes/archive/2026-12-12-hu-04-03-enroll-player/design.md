# Design: HU-04.03

## Context

`Billing` tiene conceptos y paquetes. No hay inscripciones ni cobros, y `People.Contracts` y `Billing.Contracts` están vacíos. La inscripción necesita datos de `People` (estado y acudiente principal) y `People` necesita saber de cobros antes de borrar.

## Goals / Non-Goals

**Goals:** criterios 1 a 14.
**Non-Goals:** quitar cobros (HU-04.09), pantallas (HU-04.10), registro e inscripción juntos (HU-04.11), mensualidades siguientes (HU-04.05), pagos (EP-05).

## Contrato

Ver la historia. Tres slices en `Modules/Billing/Features/`: `EnrollPlayer`, `AssignCharges`, `GetEnrollment`. `EnrollPlayer` responde 201 con `Location` a `/players/{playerId}/enrollment`.

## Tablas

Todas con `tenant_id`, auditoría y clave alterna `(tenant_id, id)`; FK compuestas. No hay borrado.

| Tabla | Columnas propias | Reglas |
|---|---|---|
| `enrollments` | `player_id`, `package_id?`, `billing_day`, `start_date`, `end_date?`, `status` | día 1 a 28; única `(tenant_id, player_id)` donde `status <> 'ENDED'` |
| `enrollment_items` | `enrollment_id`, `concept_id`, `price`, `regular_price?`, `promo_until_period?`, `discount_reason?`, `start_period`, `end_period?`, **`voided_at?`** | montos ≥ 0; periodos `YYYY-MM` |
| `charges` | **`enrollment_id?`**, `enrollment_item_id?`, `player_id?`, `concept_id`, `responsible_guardian_id`, `description`, `period?`, `amount`, `due_date`, `status`, `void_reason?` | `amount` ≥ 0; VOID exige motivo; única `(enrollment_item_id, period)` |

- `charges.enrollment_id` es nueva frente a 5.4: sin ella, un cobro único de la inscripción no se distingue de un cobro suelto (HU-04.04) y HU-04.09 no sabría cuáles anular.
- `enrollment_items.voided_at` es nueva: el ítem no se borra y HU-04.05 debe saltarlo.
- Las FK a `players` y `guardians` se crean con SQL en la migración: `Billing` no referencia las entidades de `People`.

**Permisos:** `app_api` con `select, insert, update` (sin `delete`); `anon` y `authenticated` sin privilegios.

| Tabla | select | insert | update |
|---|---|---|---|
| `enrollments` | OWNER, ADMIN, STAFF | OWNER, ADMIN, STAFF | OWNER, ADMIN, STAFF |
| `enrollment_items` | OWNER, ADMIN, STAFF | OWNER, ADMIN, STAFF | OWNER, ADMIN |
| `charges` | OWNER, ADMIN, STAFF | OWNER, ADMIN, STAFF | OWNER, ADMIN |

Trigger `guard_charge`: en `update` solo cambian `status`, `void_reason`, `updated_at` y `updated_by`. Sigue el patrón de `guard_data_consent`.

## Decisions

- **Precios** (`Domain/`, puro y con pruebas unitarias). Paquete: `price` del ítem, o el de lista si está vacío, por `quantity`. Con `promo_months`: `regular_price` = lista por cantidad y `promo_until_period` = periodo inicial + meses − 1. `discount_reason` = nombre del paquete cuando difiere de la lista. Suelto: lista, cantidad 1. Un monto que no cabe en `numeric(12,2)` → 400.
- **Sin precio en la petición.** `items` es `[{ conceptId }]`: STAFF inscribe y no puede poner precios; los descuentos salen de un paquete, que crean OWNER y ADMIN.
- **Primer cobro:** ítem mensual → cobro con `period` = mes de `startDate`, descripción «<concepto> <mes> <año>»; concepto único → cobro sin periodo ni ítem. `due_date` = mayor entre hoy y `startDate`. Monto 0 → `PAID`.
- **Puertos.** `People.Contracts.IPlayerDirectory`: estado y acudiente principal de un jugador no borrado. `Billing.Contracts.IPlayerCharges`: ¿tiene cobros?, ¿responde por alguno?, cerrar sus inscripciones. Razón (6.1): es el único camino entre módulos.
- **Concurrencia.** Inscribir y asignar van en `SerializableTransaction` (ya reintenta `40001`, `40P01` y `23505`): el reintento relee y responde 409. `DeletePlayer` y `DeleteGuardian` ya son serializables; consultan el puerto dentro de su transacción, con el mismo `AppDbContext`.
- **Huérfanos.** `DeletePlayer` no borra a un acudiente sin jugadores que responda por cobros no anulados.
- **«Con pagos»** no aplica aquí: no existe `payments` hasta EP-05.
- **Archivos:** `Billing/{Domain,Features,Persistence}`, `Billing.Contracts`, `People.Contracts`, adaptadores de cada puerto, `ConceptUse`, `database/policies/{enrollments,enrollment_items,charges}.sql`, `database/functions/guard_charge.sql`, migración `AddEnrollments`.

## Risks / Trade-offs

- [STAFF puede actualizar `enrollments` en la base, también el estado] → la API solo lo cambia al asignar cobros; no hay ruta que cambie el estado.
- [El resumen del celular y la API calculan lo mismo] → la API manda; HU-04.10 prueba el cálculo con los mismos casos.
