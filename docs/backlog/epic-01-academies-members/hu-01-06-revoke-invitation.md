# HU-01.06 Cancelar una invitación
MVP · S · Depende de: HU-01.03, HU-01.11

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica
Cambio: openspec/changes/hu-01-06-revoke-invitation

**Descripción:** como owner o admin, quiero cancelar una invitación pendiente, para que el enlace deje de servir si me equivoqué de correo o de rol.

**Criterios de aceptación**
1. `[Int]` Dado un owner o admin y una invitación pendiente, cuando la cancela, entonces queda con `revoked_at` → 200 y sale de la lista de pendientes (HU-01.03).
2. `[Int]` Dado el enlace de una invitación cancelada, cuando alguien lo acepta, entonces responde igual que una invitación que no existe (HU-01.04) y no se crea la membresía.
3. `[Int]` Dada una invitación ya aceptada o ya cancelada, entonces responde 409 `INVITATION_NOT_PENDING` y nada cambia.
4. `[Int]` Dado un STAFF o VIEWER, entonces responde 403 `INSUFFICIENT_ROLE`; dada una invitación de otra academia, 404. La base también lo impide.
5. `[Int]` Dado el mismo correo después de cancelar, cuando se invita otra vez, entonces se crea una invitación nueva.
6. `[Int]` La cancelación queda en `audit_logs` con su autor.
7. `[M]` En el móvil, al tocar una invitación pendiente en "Miembros" (HU-01.11) se abre su hoja de acciones (boceto 21b) con "Cancelar invitación", que pide confirmación ("El enlace dejará de servir"), actualiza la lista y muestra el aviso "Invitación cancelada". La invitación del dueño(a) no tiene acciones.
8. `[Int]` Dada la invitación del dueño(a), que envía la plataforma (HU-01.09), cuando un owner o admin la cancela, entonces responde 403 `INSUFFICIENT_ROLE` y nada cambia; la base también lo impide.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/invitations/{invitationId}/revoke` (OWNER, ADMIN) → 200 `{ id, revokedAt }`
- Errores: 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `INVITATION_NOT_PENDING`

**Notas técnicas:** la invitación nunca se borra: se cierra con fecha (`revoked_at`, 5.2), como las autorizaciones. Verificado en la evaluación (2026-12-06): el índice único parcial de `email` excluye las canceladas (criterio 5); `accept_invitation` y `preview_invitation` ya tratan una cancelada como inexistente (criterio 2); la política de cambio de `tenant_invitations` excluye las de rol OWNER. La invitación OWNER solo la cancela o renueva la plataforma (decisión del Product Owner, 2026-12-06). Pasa al MVP por decisión del Product Owner (2026-12-04).

**Impacto en arquitectura:** —
**Impacto en documentación:** [6.2](../../conventions.md) (código `INVITATION_NOT_PENDING`).
