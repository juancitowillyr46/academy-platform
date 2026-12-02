# HU-01.04 Aceptar una invitación
MVP · M · Depende de: HU-01.03

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

**Descripción:** como invitado, quiero aceptar la invitación, para tener acceso a la academia.

**Criterios de aceptación**
1. `[Int]` Dado un usuario con sesión, token válido y correo coincidente, cuando acepta, entonces se crea la membresía y se marca `accepted_at` → 200.
2. `[Int]` Dado un token vencido, revocado o ya usado, entonces responde 410 `INVITATION_EXPIRED`.
3. `[Int]` Dado un correo distinto al de la invitación, entonces responde 403 `INVITATION_EMAIL_MISMATCH`.
4. `[Int]` Dado un usuario que ya pertenece a otra academia, cuando acepta, entonces conserva sus otras membresías.

**Contrato**
- `POST /api/v1/invitations/{token}/accept` → 200
- Respuesta: `{ tenantId, name, role }`
- Errores: 401 `UNAUTHENTICATED` · 403 `INVITATION_EMAIL_MISMATCH` · 410 `INVITATION_EXPIRED`

**Notas técnicas:** no lleva `tenantId` en la ruta; el tenant sale de la invitación.
**Nota de HU-00.10:** desde HU-00.10, `tenant_members`, `tenant_invitations`, `tenant_branding` y `tenant_legal_profiles` llevan el filtro `Tenant`, y RLS exige la academia de la ruta. Como este caso de uso no tiene academia en la ruta, necesita una función propia en `database/functions/` (como `resolve_tenant_access`), acotada al usuario de la sesión y sin permisos para `anon` ni `authenticated`.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `INVITATION_EXPIRED`, `INVITATION_EMAIL_MISMATCH`.
