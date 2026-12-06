## Contrato

**`POST /api/v1/tenants/{tenantId}/invitations/{invitationId}/revoke`** (OWNER, ADMIN)
- Sin cuerpo.
- 200 `{ id, revokedAt }` (`RevokeInvitationResponse`).
- Errores: 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `INVITATION_NOT_PENDING`.

Es `POST .../revoke` y no `DELETE`: la invitación no se borra, se cierra con fecha (6.2, 5.2).

## Archivos

- `Modules/Tenancy/.../Features/RevokeInvitation/`: endpoint (`RequireTenantRole(Owner, Admin)`), handler y response.
- `packages/domain/src/errors/messages.ts`: mensaje de `INVITATION_NOT_PENDING`.
- Móvil: en la pantalla «Miembros» (HU-01.11), la hoja de acciones de la invitación con «Cancelar invitación», `ConfirmDialog` (con «Volver» en lugar de «Cancelar», para no confundir las dos acciones) y la recarga de la lista.

## Handler

1. En una transacción `RepeatableRead`, lee la invitación por `id` con el filtro del tenant: si no existe en la academia de la ruta → 404; rol `Owner` → 403 `INSUFFICIENT_ROLE`.
2. `AcceptedAt` o `RevokedAt` con valor → 409 `INVITATION_NOT_PENDING`.
3. Si otra petición cambió la fila entre la lectura y la escritura, la base rechaza la escritura (`40001`): se vuelve a intentar (hasta 5 veces) y la nueva lectura ya no está pendiente.
4. Si sigue pendiente: `RevokedAt = now`, `SaveChanges` (el interceptor registra el historial y `updated_*`), y confirma la transacción.

## Decisiones

- **Cambios al mismo tiempo.** `RepeatableRead` con reintento ante `40001`, como `SaveLegalProfile`, en lugar de `for update`: la regla de arquitectura `RawSqlRules` no permite SQL directo en este slice. Aceptar y cancelar a la vez nunca dejan la invitación aceptada y cancelada: la segunda escritura se rechaza y, al leer de nuevo, ya no está pendiente. Ningún criterio lo pide, así que no lleva prueba propia; las de los criterios 1 a 3 cubren cada camino.
- **Invitación vencida.** Si no fue aceptada ni cancelada, se puede cancelar (200). La historia solo rechaza las aceptadas y las canceladas, y una vencida ya no sale en la lista.
- **Invitación del dueño(a).** 403 `INSUFFICIENT_ROLE` desde la API; la base ya lo impide (`role <> 'OWNER'` en `tenant_invitations_update`). En el móvil su fila no tiene «›».
- **Sin migración.** La política de cambio, `revoked_at` y el índice parcial ya existen (verificado en la evaluación, 2026-12-06).
