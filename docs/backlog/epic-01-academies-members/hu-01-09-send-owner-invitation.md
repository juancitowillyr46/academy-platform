# HU-01.09 Enviar la invitación del owner
MVP · S · Depende de: HU-01.03

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-01-09-send-owner-invitation

**Descripción:** como administrador de plataforma, quiero enviar la invitación OWNER de una academia nueva, para que su owner pueda entrar.

**Criterios de aceptación**
1. `[Int]` Dado un administrador de plataforma y una academia con invitación OWNER sin aceptar, cuando la envía, entonces sale el correo con un token nuevo, la invitación vence en 7 días (aunque estuviera vencida) y el enlace anterior deja de valer → 200. La base guarda solo el hash.
2. `[Int]` Dado un usuario que no es administrador de plataforma, entonces responde 403 `INSUFFICIENT_ROLE` (sin sesión, 401) y no cambia nada; tampoco puede hacerlo directamente en la base, ni `anon` ni `authenticated`.
3. `[Int]` Dada una academia inexistente, entonces responde 404 `RESOURCE_NOT_FOUND`; suspendida, 403 `TENANT_SUSPENDED`; sin invitación OWNER pendiente, 409 `NO_PENDING_INVITATION`. No cambia nada y no se envía el correo.
4. `[Int]` Dado un fallo al enviar el correo, entonces responde 503 `EMAIL_NOT_SENT` y no se guarda ningún cambio.
5. `[Int]` Dado un envío, entonces `audit_logs` guarda el cambio en la misma transacción, con el administrador como autor y sin el token ni el hash.
6. `[Int]` Dado un administrador de plataforma, cuando envía la invitación, entonces no obtiene acceso a los datos de la academia y no cambian las demás invitaciones, de esa academia ni de otras.
7. `[Int]` Dados dos envíos simultáneos, entonces ambos responden 200, hay una sola invitación y solo vale el enlace del último.

**Contrato**
- `POST /api/v1/platform/tenants/{id}/owner-invitation/send` → 200, sin cuerpo
- Respuesta: `{ id, email, expiresAt }`
- Errores: 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `NO_PENDING_INVITATION` · 503 `EMAIL_NOT_SENT`

**Notas técnicas:** el administrador no es miembro y RLS le impide leer o cambiar la invitación: lo hace una función de la base, que también escribe `audit_logs` (segunda excepción al interceptor). El correo y el token son los de HU-01.03. Corregir el correo del owner queda fuera ([pendientes](../../open-questions.md)).
**Impacto en arquitectura:** función `renew_owner_invitation`.
**Impacto en documentación:** [4.3](../../security.md) (envío de la invitación OWNER), [3.2](../../architecture.md) y [5.2 y 5.4](../../data-model.md) (excepción de auditoría), catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `NO_PENDING_INVITATION`; `CLAUDE.md` (excepción de auditoría).
