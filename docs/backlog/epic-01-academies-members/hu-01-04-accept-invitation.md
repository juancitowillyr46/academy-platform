# HU-01.04 Aceptar una invitación
MVP · M · Depende de: HU-01.03

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-01-04-accept-invitation

**Descripción:** como invitado, quiero aceptar la invitación, para tener acceso a la academia.

**Criterios de aceptación**
1. `[Int]` Dado un usuario con sesión, token válido y correo coincidente y confirmado, cuando acepta, entonces se crea la membresía ACTIVE con el rol de la invitación (incluido OWNER) y se marca `accepted_at` → 200. La academia aparece en su lista.
2. `[Int]` Dado un token vencido, revocado, ya usado o desconocido, entonces responde 410 `INVITATION_EXPIRED` y no cambia nada.
3. `[Int]` Dado un correo distinto al de la invitación, entonces responde 403 `INVITATION_EMAIL_MISMATCH` y no cambia nada.
4. `[Int]` Dado un usuario que ya pertenece a otra academia, cuando acepta, entonces conserva sus otras membresías.
5. `[Int]` Dado un usuario cuyo correo no está confirmado, entonces responde 403 `EMAIL_NOT_CONFIRMED` y no cambia nada.
6. `[Int]` Dado un usuario que ya es miembro activo de esa academia, entonces responde 409 `ALREADY_MEMBER`; si está deshabilitado, 409 `MEMBER_DISABLED`. No cambian la membresía ni la invitación.
7. `[Int]` Dada una academia suspendida, entonces responde 403 `TENANT_SUSPENDED` y no cambia nada.
8. `[Int]` Dadas dos aceptaciones simultáneas del mismo usuario, entonces una responde 200 y la otra 410, y hay una sola membresía.
9. `[Int]` Dada una aceptación, entonces `audit_logs` guarda la membresía y la invitación en la misma transacción, con el usuario como autor y sin el token ni el hash.
10. `[Int]` Dada una invitación de la academia A, cuando se acepta, entonces no cambia nada en B ni en las demás invitaciones. Sin sesión responde 401. `anon` y `authenticated` no pueden ejecutar la función, y `app_api` solo actúa para el usuario de la sesión.

**Contrato**
- `POST /api/v1/invitations/{token}/accept` → 200, sin cuerpo
- Respuesta: `{ tenantId, name, role }`
- Errores: 401 `UNAUTHENTICATED` · 403 `EMAIL_NOT_CONFIRMED` · 403 `INVITATION_EMAIL_MISMATCH` · 403 `TENANT_SUSPENDED` · 409 `ALREADY_MEMBER` · 409 `MEMBER_DISABLED` · 410 `INVITATION_EXPIRED`

**Notas técnicas:** no lleva `tenantId` en la ruta; el tenant sale de la invitación. Como no hay academia en la sesión, RLS la oculta: lo hace una función de la base, acotada al usuario de la sesión, que también escribe `audit_logs` (tercera excepción al interceptor). Los errores se revisan en este orden: 410, 403 de correo sin confirmar, 403 de otro correo, 403 de academia suspendida, 409. Crear el perfil del usuario queda fuera ([pendientes](../../open-questions.md)).
**Impacto en arquitectura:** función `accept_invitation`.
**Impacto en documentación:** [4.3](../../security.md) (aceptación), [3.2](../../architecture.md) y [5.2 y 5.4](../../data-model.md) (excepción de auditoría), catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `INVITATION_EXPIRED`, `INVITATION_EMAIL_MISMATCH`, `EMAIL_NOT_CONFIRMED`; [pendientes](../../open-questions.md) (confirmación de correo en la nube, token en los registros del proxy, creación de `profiles`); `CLAUDE.md` (excepción de auditoría).
