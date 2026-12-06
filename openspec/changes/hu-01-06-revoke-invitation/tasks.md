# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Int]` En `Tenancy/InvitationTests`: cancelar como owner y como admin (200, `revoked_at`, sale de pendientes); aceptar la cancelada → como inexistente y sin membresía; aceptada o ya cancelada → 409; STAFF y VIEWER → 403; otra academia → 404 y sigue pendiente; `update` directo con sesión de staff → 0 filas; invitar otra vez el mismo correo → 201; historial con autor; invitación OWNER → 403 y `update` directo con sesión del owner → 0 filas
- [x] 1.2 Confirmar que las pruebas nuevas fallan (12 de 13; la de sesión requerida ya pasaba)

## 2. API

- [x] 2.1 Slice `RevokeInvitation`
- [x] 2.2 Mensaje de `INVITATION_NOT_PENDING` en `packages/domain`
- [x] 2.3 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; todas las pruebas de la API pasan

## 3. Móvil

- [x] 3.1 Hoja de acciones de la invitación en «Miembros» con «Cancelar invitación» y su confirmación; sin acciones para la del dueño(a)
- [x] 3.2 `pnpm` lint, typecheck y Jest del móvil pasan
- [x] 3.3 Aviso «Invitación cancelada» al cancelar (ajuste aprobado tras la prueba en el celular, 2026-12-06); lint, typecheck y Jest pasan

## 4. Revisión manual en el celular `[M]`

- [ ] 4.1 Criterio 7 con owner y admin, en claro y oscuro (al final del flujo). Detener Supabase, la API y Metro al terminar

## 5. Cierre

- [x] 5.1 Aplicar los impactos en `docs/`: 6.2 de `conventions.md` (`INVITATION_NOT_PENDING`)
- [x] 5.2 Autorrevisión de aislamiento (8 puntos); pedir la revisión del Product Owner en el PR (permisos). Sin hallazgos en los 8 puntos
- [ ] 5.3 Marcar la historia como Hecha en la tabla de EP-01
- [ ] 5.4 `openspec validate --strict`
