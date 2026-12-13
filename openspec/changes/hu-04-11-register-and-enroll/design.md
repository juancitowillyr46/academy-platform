# Design: HU-04.11

## Contrato

`POST /api/v1/tenants/{tenantId}/players` agrega `enrollment?: { packageId?, items?: [{ conceptId }], billingDay, startDate }` y la respuesta `enrollmentId`. Errores: los de HU-02.23 y HU-04.03.

## Decisions

- **Opcional, no obligatorio.** La regla «todo jugador queda inscrito» la pone la API sin romper el contrato ni las pruebas que registran sin inscripción.
- **Transacción.** `RegisterPlayerHandler` abre una transacción serializable: guarda las personas y luego llama a `Billing.Contracts.IEnrollPlayer`, con el mismo `AppDbContext`; reintenta también ante `40001`. Un error del puerto no confirma la transacción.
- **Las mismas reglas** que `EnrollPlayer`: el puerto y el slice comparten el caso de uso dentro de `Billing`.
- **Migración de datos** en SQL: `insert ... select` de los ACTIVE no borrados sin inscripción no terminada; `gen_random_uuid()`, sin `created_by` ni `audit_logs`. Corre con el usuario de migraciones, que salta RLS: la prueba revisa que cada fila quede en la academia de su jugador.
- **Móvil:** paso 3 con el selector de HU-04.10; la autorización se sigue guardando después (HU-02.17).

## Risks / Trade-offs

- [La transacción serializable del registro choca más] → ya reintenta hasta 5 veces; las pruebas de concurrencia de HU-02.18 deben seguir en verde.
- [Un reintento tras una respuesta perdida] → `DOCUMENT_ALREADY_EXISTS`, como hoy; la inscripción ya quedó.
