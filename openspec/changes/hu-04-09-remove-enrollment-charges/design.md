# Design: HU-04.09

## Contrato

`POST /api/v1/tenants/{tenantId}/enrollments/{enrollmentId}/charges/void` (OWNER, ADMIN) · `{ reason }` → 200 con la inscripción (HU-04.03), sin ítems ni cobros.
Errores: 400 `VALIDATION_ERROR` · 401 · 403 `INSUFFICIENT_ROLE` / `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `CHARGE_HAS_PAYMENTS` / `ENROLLMENT_WITHOUT_CHARGES`.

## Decisions

- **Todo o nada**, en `SerializableTransaction`: se leen los cobros con `enrollment_id` y los ítems sin `voided_at`.
- **«Con pagos»** mientras no exista `payments`: `PARTIAL`, o `PAID` con monto mayor que 0. EP-05 debe sumar las asignaciones de pago a esta regla; la prueba fija el estado directamente en la base.
- **Qué queda:** cobros `VOID` con `void_reason`; ítems con `voided_at`; `enrollments.package_id` vacío; `status`, `start_date` y `billing_day` sin cambios.
- **La regla vive en la entidad** (`charge.Void(reason)`, 6.1), que HU-04.06 reutiliza.
- **Permisos:** las políticas de HU-04.03 ya limitan `update` de `charges` e ítems a OWNER y ADMIN.
